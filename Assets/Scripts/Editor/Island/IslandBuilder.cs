using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using LighthouseKeeper.Environment.Island;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace LighthouseKeeper.EditorTools.Island
{
  /// <summary>
  /// Builds Black Harbour Isle from <see cref="IslandLayout"/> (docs/terrain.md): four terrain tiles, splat painting,
  /// blockout shapes for every structure and landmark, labelled layout markers, and the beam-sector gizmo.
  /// Everything generated lives under "===== TERRAIN ===== / Island (generated)" and is replaced on every rebuild.
  /// </summary>
  public static class IslandBuilder
  {
    const string ScenePath = "Assets/Scenes/BlackHarborIsle.unity";
    const string AssetFolder = "Assets/Scenes/BlackHarborIsle/Island";
    const string MaterialFolder = AssetFolder + "/Materials";
    const string TerrainRootName = "===== TERRAIN =====";
    const string BuildingsRootName = "===== BUILDINGS =====";
    const string GeneratedName = "Island (generated)";

    const int Tiles = 2;
    const float TileSize = 1024f;
    const float MinY = -40f;
    const float HeightRange = 160f;
    const int HeightRes = 1025;
    const int AlphaRes = 512;
    static readonly Vector2 Origin = new(-1536f, -1024f);

    enum Layer { Moor, Turf, Granite, WetGranite, Shingle, Peat, Path }

    static readonly string[] LayerPaths =
    {
      "Assets/Environment/TerrainLayers/A_grass_02/A_grass_02.terrainlayer", // moor / heather
      "Assets/Environment/TerrainLayers/A_grass_01/A_grass_01.terrainlayer", // cliff-top turf
      "Assets/Environment/TerrainLayers/A_rock_01/A_rock_01.terrainlayer",   // granite
      "Assets/Environment/TerrainLayers/A_rock_02/A_rock_02.terrainlayer",   // wet granite, reef
      "Assets/Environment/TerrainLayers/A_sand_01/A_sand_01.terrainlayer",   // shingle, seabed
      "Assets/Environment/TerrainLayers/A_soil_01/A_soil_01.terrainlayer",   // peat
      "Assets/Environment/TerrainLayers/A_soil_02/A_soil_02.terrainlayer",   // paths
    };

    // ------------------------------------------------------------------ entry points

    [MenuItem("Lighthouse Keeper/Island/Rebuild Island")]
    static void RebuildMenu()
    {
      Build();
      MoveLegacyObjectsToLayout();
      EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    [MenuItem("Lighthouse Keeper/Island/Move Legacy Buildings To Layout")]
    static void RelocateMenu()
    {
      MoveLegacyObjectsToLayout();
      EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    /// <summary>Batch-mode entry: unity run &lt;project&gt; -- -executeMethod LighthouseKeeper.EditorTools.Island.IslandBuilder.BuildFromCommandLine</summary>
    public static void BuildFromCommandLine()
    {
      try
      {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Build();
        MoveLegacyObjectsToLayout();
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        string preview = GetArg("-islandPreview");
        if (!string.IsNullOrEmpty(preview)) ExportPreview(preview);
        Debug.Log("[IslandBuilder] Done.");
      }
      catch (Exception e)
      {
        Debug.LogException(e);
        EditorApplication.Exit(1);
      }
    }

    public static void Build()
    {
      var sw = Stopwatch.StartNew();
      EnsureFolder(AssetFolder);
      EnsureFolder(MaterialFolder);

      var terrainRoot = FindRoot(TerrainRootName) ?? new GameObject(TerrainRootName);
      var old = terrainRoot.transform.Find(GeneratedName);
      if (old) Object.DestroyImmediate(old.gameObject);

      var root = new GameObject(GeneratedName).transform;
      root.SetParent(terrainRoot.transform, false);

      BuildTerrain(root);
      Debug.Log($"[IslandBuilder] Terrain built in {sw.Elapsed.TotalSeconds:F1}s");
      BuildBlockout(root);
      BuildMarkers(root);
      Debug.Log($"[IslandBuilder] Island built in {sw.Elapsed.TotalSeconds:F1}s");
    }

    // ------------------------------------------------------------------ terrain

    static void BuildTerrain(Transform root)
    {
      var layers = LayerPaths.Select(p =>
      {
        var l = AssetDatabase.LoadAssetAtPath<TerrainLayer>(p);
        if (l == null) throw new Exception($"Terrain layer missing: {p}");
        return l;
      }).ToArray();

      var material = LoadOrCreateMaterial("Island_Terrain", "Universal Render Pipeline/Terrain/Lit", Color.white);
      var group = new GameObject("Terrain").transform;
      group.SetParent(root, false);

      var terrains = new Terrain[Tiles, Tiles];
      for (int tz = 0; tz < Tiles; tz++)
      for (int tx = 0; tx < Tiles; tx++)
      {
        float x0 = Origin.x + tx * TileSize;
        float z0 = Origin.y + tz * TileSize;
        string path = $"{AssetFolder}/Island_{tx}_{tz}.asset";

        var data = AssetDatabase.LoadAssetAtPath<TerrainData>(path);
        bool created = data == null;
        if (created) data = new TerrainData();
        data.heightmapResolution = HeightRes;
        data.size = new Vector3(TileSize, HeightRange, TileSize);
        data.alphamapResolution = AlphaRes;
        data.baseMapResolution = 1024;
        data.terrainLayers = layers;

        // heights
        var heights = new float[HeightRes, HeightRes];
        float step = TileSize / (HeightRes - 1);
        Parallel.For(0, HeightRes, i =>
        {
          float z = z0 + i * step;
          for (int j = 0; j < HeightRes; j++)
            heights[i, j] = Mathf.Clamp01((IslandHeightField.Height(x0 + j * step, z) - MinY) / HeightRange);
        });
        data.SetHeights(0, 0, heights);

        // splat: slope and height read back on the main thread, the rest in parallel
        var slope = new float[AlphaRes, AlphaRes];
        var height = new float[AlphaRes, AlphaRes];
        for (int i = 0; i < AlphaRes; i++)
        for (int j = 0; j < AlphaRes; j++)
        {
          float u = j / (float)(AlphaRes - 1), v = i / (float)(AlphaRes - 1);
          slope[i, j] = data.GetSteepness(u, v);
          height[i, j] = data.GetInterpolatedHeight(u, v) + MinY;
        }

        int n = layers.Length;
        var alpha = new float[AlphaRes, AlphaRes, n];
        float aStep = TileSize / (AlphaRes - 1);
        Parallel.For(0, AlphaRes, i =>
        {
          var w = new float[n];
          float z = z0 + i * aStep;
          for (int j = 0; j < AlphaRes; j++)
          {
            float x = x0 + j * aStep;
            Splat(x, z, height[i, j], slope[i, j], w);
            for (int k = 0; k < n; k++) alpha[i, j, k] = w[k];
          }
        });
        data.SetAlphamaps(0, 0, alpha);

        if (created) AssetDatabase.CreateAsset(data, path);
        else EditorUtility.SetDirty(data);

        var go = Terrain.CreateTerrainGameObject(data);
        go.name = $"Island_{tx}_{tz}";
        go.transform.SetParent(group, false);
        go.transform.position = new Vector3(x0, MinY, z0);
        go.layer = LayerMask.NameToLayer("Terrain");
        go.isStatic = true;

        var t = go.GetComponent<Terrain>();
        t.materialTemplate = material;
        t.heightmapPixelError = 4;
        t.basemapDistance = 400;
        t.drawInstanced = true;
        t.groupingID = 7;
        t.allowAutoConnect = true;
        terrains[tx, tz] = t;
      }

      for (int tz = 0; tz < Tiles; tz++)
      for (int tx = 0; tx < Tiles; tx++)
      {
        Terrain Get(int x, int z) => x < 0 || z < 0 || x >= Tiles || z >= Tiles ? null : terrains[x, z];
        terrains[tx, tz].SetNeighbors(Get(tx - 1, tz), Get(tx, tz + 1), Get(tx + 1, tz), Get(tx, tz - 1));
      }
    }

    static void Splat(float x, float z, float h, float slope, float[] w)
    {
      Array.Clear(w, 0, w.Length);
      var s = IslandHeightField.Evaluate(x, z);

      if (h < -0.3f)
      {
        // seabed: sand, with wet rock on the Teeth and the Reef Walk
        w[(int)Layer.Shingle] = 1f;
        if (s.IsTeeth || h > -2f) Blend(w, Layer.WetGranite, 0.85f);
        return;
      }

      w[(int)Layer.Moor] = 1f;
      Blend(w, Layer.Turf, IslandHeightField.Smooth(70f, 20f, s.CoastDistance) * 0.85f);
      Blend(w, Layer.Granite, IslandHeightField.Smooth(70f, 90f, h) * 0.5f);

      float moss = IslandHeightField.Smooth(120f, 60f, Vector2.Distance(new Vector2(x, z), IslandLayout.TheMoss));
      float cuts = IslandHeightField.Smooth(90f, 40f, Vector2.Distance(new Vector2(x, z), new Vector2(-640, 120)));
      float patches = IslandHeightField.Smooth(0.6f, 0.7f, IslandHeightField.Fbm(x, z, 90f, 71, 3));
      Blend(w, Layer.Peat, Mathf.Max(moss, Mathf.Max(cuts * 0.8f, patches * 0.6f)));

      if (s.GillDistance < s.GillHalfWidth + 3f) Blend(w, Layer.WetGranite, 0.7f);

      Blend(w, Layer.Shingle, IslandHeightField.Smooth(3.6f, 2.2f, h) * IslandHeightField.Smooth(60f, 20f, s.CoastDistance));

      float cliff = IslandHeightField.Smooth(30f, 42f, slope);
      Blend(w, h < 12f ? Layer.WetGranite : Layer.Granite, cliff);

      float pathDistance = float.MaxValue;
      foreach (var path in IslandLayout.Paths)
      {
        IslandHeightField.PolylineDistance(x, z, path, out float d, out _);
        pathDistance = Mathf.Min(pathDistance, d);
      }
      Blend(w, Layer.Path, IslandHeightField.Smooth(2.4f, 1.3f, pathDistance) * (1f - cliff));

      float sum = w.Sum();
      for (int k = 0; k < w.Length; k++) w[k] /= sum;
    }

    static void Blend(float[] w, Layer layer, float amount)
    {
      amount = Mathf.Clamp01(amount);
      if (amount <= 0f) return;
      for (int k = 0; k < w.Length; k++) w[k] *= 1f - amount;
      w[(int)layer] += amount;
    }

    // ------------------------------------------------------------------ blockout

    static Material stone, building, ruin, wood, metal, rust, litLayer, underground, quarry;

    static void BuildBlockout(Transform root)
    {
      stone = LoadOrCreateMaterial("Blockout_Stone", null, new Color(0.42f, 0.42f, 0.40f));
      building = LoadOrCreateMaterial("Blockout_Building", null, new Color(0.78f, 0.77f, 0.72f));
      ruin = LoadOrCreateMaterial("Blockout_Ruin", null, new Color(0.30f, 0.30f, 0.29f));
      wood = LoadOrCreateMaterial("Blockout_Wood", null, new Color(0.40f, 0.29f, 0.18f));
      metal = LoadOrCreateMaterial("Blockout_Metal", null, new Color(0.25f, 0.27f, 0.30f));
      rust = LoadOrCreateMaterial("Blockout_Rust", null, new Color(0.38f, 0.20f, 0.12f));
      litLayer = LoadOrCreateMaterial("Blockout_LitLayer", null, new Color(0.55f, 0.80f, 1.00f));
      underground = LoadOrCreateMaterial("Blockout_Underground", null, new Color(0.45f, 0.25f, 0.55f));
      quarry = LoadOrCreateMaterial("Blockout_Quarry", null, new Color(0.08f, 0.08f, 0.10f));

      var blockout = Group(root, "Blockout");

      // --- headland and Landing
      var headland = Group(blockout, "Headland and Landing");
      var liftFoot = Ground(IslandLayout.LiftFoot);
      var liftTop = Ground(IslandLayout.LiftTop);
      Box(headland, "Cargo Lift (shaft)", new Vector3(liftFoot.x, (liftFoot.y + liftTop.y) / 2f + 1f, liftFoot.z),
        new Vector3(3f, liftTop.y - liftFoot.y + 2f, 3f), 35f, metal);
      Box(headland, "Cargo Lift (top platform)", liftTop + Vector3.up * 0.2f, new Vector3(4f, 0.4f, 4f), 35f, wood);

      var stair = Group(headland, "Cliff Stair (intact, collapses Night 4)");
      var stairPoints = new[]
      {
        Ground(new Vector2(-60, -92), 0.2f), new Vector3(-78, 28, -104), new Vector3(-66, 19, -114),
        new Vector3(-86, 10, -120), Ground(new Vector2(-98, -134), 0.2f),
      };
      for (int i = 0; i < stairPoints.Length - 1; i++)
      {
        Beam(stair, $"Flight {i + 1}", stairPoints[i], stairPoints[i + 1], 1.6f, 0.4f, wood);
        if (i > 0) Box(stair, $"Landing {i}", stairPoints[i], new Vector3(2.4f, 0.4f, 2.4f), 0f, wood);
      }

      BoxOnGround(headland, "Boathouse", new Vector2(-128, -142), new Vector3(8f, 6f, 12f), 135f, wood);
      BoxOnGround(headland, "Platelayer's Hut", IslandLayout.PlatelayersHut, new Vector3(4f, 3f, 3f), 10f, building);

      // --- tramway
      var tram = Group(blockout, "Tramway");
      var tramPoints = Resample(IslandLayout.Tramway, 8f);
      for (int i = 0; i < tramPoints.Count - 1; i++)
        Beam(tram, $"Rail {i:00}", Ground(tramPoints[i], 0.15f), Ground(tramPoints[i + 1], 0.15f), 1.5f, 0.25f, metal, false);

      // --- oil house extras (the shed itself is the legacy StorageShed, moved here)
      Cylinder(blockout, "Oil House Fuel Tank", Ground(new Vector2(-372, -68)), 3f, 3f, rust);

      // --- Surge Memorial
      var memorial = Group(blockout, "Surge Memorial");
      var m = Ground(IslandLayout.SurgeMemorial);
      Box(memorial, "Step 1", m + Vector3.up * 0.3f, new Vector3(4f, 0.6f, 4f), 0f, stone);
      Box(memorial, "Step 2", m + Vector3.up * 0.9f, new Vector3(2.6f, 0.6f, 2.6f), 0f, stone);
      Box(memorial, "Obelisk", m + Vector3.up * 3.7f, new Vector3(1.1f, 5f, 1.1f), 0f, stone);
      for (int i = 0; i < 4; i++)
      {
        float a = i * 90f * Mathf.Deg2Rad;
        var offset = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * 3f;
        Box(memorial, $"Railing {i + 1}", m + offset + Vector3.up * 0.5f, new Vector3(6f, 1f, 0.05f), i * 90f, metal);
      }

      // --- the Gill bridge
      var gillDir = (IslandLayout.Gill[3] - IslandLayout.Gill[2]).normalized;
      var across = new Vector2(-gillDir.y, gillDir.x);
      var bridgeA = IslandLayout.GillBridge + across * 10f;
      var bridgeB = IslandLayout.GillBridge - across * 10f;
      Beam(blockout, "Gill Bridge", Ground(bridgeA, 0.15f), Ground(bridgeB, 0.15f), 1.5f, 0.3f, wood);

      // --- Cairn Hill
      var cairn = Group(blockout, "Cairn Hill");
      BoxOnGround(cairn, "Wireless Hut", IslandLayout.WirelessHut, new Vector3(6f, 3f, 4f), 20f, building);
      Cylinder(cairn, "Wireless Mast", Ground(IslandLayout.Mast), 0.5f, 25f, metal);
      Prim(PrimitiveType.Sphere, cairn, "Summit Cairn", Ground(IslandLayout.CairnSummit), new Vector3(4f, 2.5f, 4f), Quaternion.identity, stone, true);

      BuildVillage(Group(blockout, "Village and Harbour"));
      BuildBeaconRing(Group(blockout, "Beacon Ring"));

      // --- Gull Cliffs rope
      var gull = Group(blockout, "Gull Cliffs Rope");
      var ropeTop = Ground(IslandLayout.GullRopeTop);
      var ropeFoot = Ground(IslandLayout.GullRopeFoot);
      Cylinder(gull, "Anchor (top)", ropeTop, 0.3f, 1.2f, wood);
      Cylinder(gull, "Anchor (foot)", ropeFoot, 0.3f, 1.2f, wood);
      Beam(gull, "Rope", ropeTop + Vector3.up, ropeFoot + Vector3.up, 0.06f, 0.06f, wood, false);

      // --- the Aurelia
      var aurelia = Group(blockout, "Wreck of the Aurelia");
      var hullRot = Quaternion.Euler(-3f, 30f, 8f);
      var hullCentre = new Vector3(IslandLayout.Aurelia.x, 3f, IslandLayout.Aurelia.y);
      Prim(PrimitiveType.Cube, aurelia, "Hull", hullCentre, new Vector3(11f, 10f, 75f), hullRot, rust, true);
      Prim(PrimitiveType.Cube, aurelia, "Deckhouse (refuge)", hullCentre + hullRot * new Vector3(0, 7f, -20f),
        new Vector3(7f, 4f, 8f), hullRot, rust, true);

      // --- the Sounding (sea stack), lens quarry, Sounding Door
      var sounding = Group(blockout, "The Sounding");
      Prim(PrimitiveType.Cylinder, sounding, "Sea Stack", new Vector3(IslandLayout.Sounding.x, 5f, IslandLayout.Sounding.y),
        new Vector3(70f, 40f, 50f), Quaternion.identity, quarry, true);
      Box(sounding, "Lens Quarry (cut)", new Vector3(IslandLayout.Sounding.x, 3f, IslandLayout.Sounding.y - 26f),
        new Vector3(12f, 6f, 8f), 0f, underground, false);

      // --- lit layer
      var lit = Group(blockout, "Lit Layer (only under the beam)");
      Beam(lit, "Causeway (held N beam only)",
        new Vector3(IslandLayout.Causeway[0].x, -1f, IslandLayout.Causeway[0].y),
        new Vector3(IslandLayout.Causeway[1].x, -1f, IslandLayout.Causeway[1].y), 5f, 4f, litLayer);

      BuildUnderground(Group(blockout, "Underground (Trust tunnels)"));

      // --- beam sectors
      var beam = new GameObject("Beam Sectors (gizmo)");
      beam.transform.SetParent(root, false);
      beam.AddComponent<BeamSectorGizmo>().drawHeight = 66f;
    }

    static void BuildVillage(Transform village)
    {
      Box(village, "Quay", new Vector3(IslandLayout.Quay.x, 0.8f, IslandLayout.Quay.y), new Vector3(6f, 3.2f, 55f), 0f, stone);
      Beam(village, "Slipway", new Vector3(-790f, 2.2f, 42f), new Vector3(-806f, -1.5f, 46f), 4f, 0.5f, stone);

      var chapel = Ground(IslandLayout.Chapel);
      Box(village, "Chapel (nave, sea window west)", chapel + Vector3.up * 3.3f, new Vector3(16f, 7f, 9f), 0f, ruin);
      Box(village, "Chapel (tower)", chapel + new Vector3(9.5f, 7f, 0f), new Vector3(4f, 14f, 4f), 0f, ruin);
      Cylinder(village, "Well", Ground(IslandLayout.Well), 2.4f, 1f, stone);
      Cylinder(village, "Dead Sycamore (churchyard)", Ground(new Vector2(-770, 112)), 0.6f, 6f, wood);

      // roofless cottages stepping up the slopes around the inlet head
      var ruins = Group(village, "Cottages (roofless)");
      var centre = new Vector2(-800, 15);
      int count = 0;
      const int maxCottages = 24;
      float[] rings = { 50f, 80f, 110f, 140f };
      foreach (float r in rings)
      {
        int steps = Mathf.RoundToInt(2f * Mathf.PI * r / 48f);
        for (int k = 0; k < steps && count < maxCottages; k++)
        {
          float a = (k + (r % 2f) * 0.5f) / steps * Mathf.PI * 2f;
          var p = centre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
          var s = IslandHeightField.Evaluate(p.x, p.y);
          if (s.Height < 3f || s.Height > 27f || s.CoastDistance < 10f) continue;
          if (Vector2.Distance(p, IslandLayout.Chapel) < 22f || Vector2.Distance(p, IslandLayout.Well) < 10f) continue;
          if (Slope(p) > 20f) continue;
          var toCentre = centre - p;
          float yaw = Mathf.Atan2(toCentre.x, toCentre.y) * Mathf.Rad2Deg;
          BoxOnGround(ruins, $"Cottage {++count:00}", p, new Vector3(7f, 3.5f, 5f), yaw, ruin, 0.4f);
        }
      }
    }

    static void BuildBeaconRing(Transform ring)
    {
      // seven stones, ring open to the sea (west)
      for (int i = 0; i < 7; i++)
      {
        float bearing = 310f + i * (280f / 6f);
        float a = bearing * Mathf.Deg2Rad;
        var p = new Vector2(IslandLayout.BeaconRing.x + Mathf.Sin(a) * 7.5f, IslandLayout.BeaconRing.y + Mathf.Cos(a) * 7.5f);
        BoxOnGround(ring, $"Standing Stone {i + 1}", p, new Vector3(1.3f, 2.6f, 0.6f), bearing, stone, 0.3f);
      }
      // three fire baskets on poles at the open (seaward) side
      for (int i = 0; i < 3; i++)
      {
        float a = (250f + i * 20f) * Mathf.Deg2Rad;
        var p = new Vector2(IslandLayout.BeaconRing.x + Mathf.Sin(a) * 9f, IslandLayout.BeaconRing.y + Mathf.Cos(a) * 9f);
        var g = Ground(p);
        Cylinder(ring, $"Fire Basket {i + 1} (pole)", g, 0.15f, 3f, rust);
        Box(ring, $"Fire Basket {i + 1} (basket)", g + Vector3.up * 3.3f, new Vector3(0.9f, 0.6f, 0.9f), 0f, rust);
      }
      // tally seats inside the ring
      for (int i = 0; i < 3; i++)
      {
        float a = (20f + i * 80f) * Mathf.Deg2Rad;
        var p = new Vector2(IslandLayout.BeaconRing.x + Mathf.Sin(a) * 4.5f, IslandLayout.BeaconRing.y + Mathf.Cos(a) * 4.5f);
        BoxOnGround(ring, $"Tally Seat {i + 1}", p, new Vector3(1.6f, 0.5f, 0.6f), 20f + i * 80f, stone, 0.1f);
      }
      // hollow cairn of wreck salvage
      var cairnPos = new Vector2(IslandLayout.BeaconRing.x + 10f, IslandLayout.BeaconRing.y - 8f);
      Prim(PrimitiveType.Sphere, ring, "Salvage Cairn", Ground(cairnPos), new Vector3(3f, 2f, 3f), Quaternion.identity, stone, true);
    }

    static void BuildUnderground(Transform ug)
    {
      var cistern = new Vector3(IslandLayout.Cistern.x, 1f, IslandLayout.Cistern.y);
      Box(ug, "Cistern", cistern, new Vector3(40f, 10f, 30f), 0f, underground, false);
      var cisternFloor = new Vector3(IslandLayout.Cistern.x, -2f, IslandLayout.Cistern.y);

      Cylinder(ug, "Cellar Shaft (tower)", new Vector3(0, 20f, 0), 2.5f, 15f, underground, false);
      Tunnel(ug, "Maintenance Tunnel (cellar hatch)", new Vector3(0, 20f, 0), new Vector3(-120f, 8f, -5f), cisternFloor);
      Tunnel(ug, "Storm Drain (to the village well)", cisternFloor, new Vector3(-500f, -1f, 30f),
        new Vector3(IslandLayout.Well.x, 0f, IslandLayout.Well.y));
      var well = Ground(IslandLayout.Well);
      Cylinder(ug, "Well Shaft", new Vector3(well.x, 0f, well.z), 1.6f, well.y, underground, false);
      Tunnel(ug, "Sea Outfall Tunnel", cisternFloor, new Vector3(IslandLayout.SeaOutfall.x, 0.5f, IslandLayout.SeaOutfall.y));
      Tunnel(ug, "North Branch (to the flooded Sounding Door)", cisternFloor, new Vector3(-120f, -3f, 80f),
        new Vector3(IslandLayout.SoundingDoor.x, -4f, IslandLayout.SoundingDoor.y));
    }

    static void Tunnel(Transform parent, string name, params Vector3[] points)
    {
      var t = Group(parent, name);
      for (int i = 0; i < points.Length - 1; i++)
        Beam(t, $"Section {i + 1}", points[i], points[i + 1], 3f, 3f, underground, false);
    }

    // ------------------------------------------------------------------ markers

    static void BuildMarkers(Transform root)
    {
      var markers = Group(root, "Layout Markers");
      void M(string name, Vector2 p, string note = null, float yOffset = 0f)
      {
        var go = new GameObject(name);
        go.transform.SetParent(markers, false);
        go.transform.position = Ground(p, yOffset);
        var marker = go.AddComponent<LayoutMarker>();
        marker.note = note;
      }

      M("Lighthouse Tower", IslandLayout.Tower, "Origin. Tower base 38 m, focal plane ~66 m.");
      M("The Landing", IslandLayout.Landing, "Jetty, boathouse, Kittiwake. Relief boat arrival.");
      M("North Strand", IslandLayout.NorthStrand, "Shingle beach; causeway starts here. Open D1.");
      M("The Moss", IslandLayout.TheMoss, "Peat bog over the cistern.");
      M("Platelayer's Hut", IslandLayout.PlatelayersHut, "Lockable refuge on the tramway.");
      M("Surge Memorial", IslandLayout.SurgeMemorial, "Landmark. Names; dark-layer scratched names track Saltmere Toll.");
      M("Oil House", IslandLayout.OilHouse, "Main fuel store. Outside Low beam range.");
      M("Gill Bridge", IslandLayout.GillBridge, "Only dry crossing of the Gill. Planks laid D2.");
      M("The Gill (north end)", IslandLayout.Gill[0], "Dead end above the bight.");
      M("Gill Mouth", IslandLayout.GillMouth, "The Gill's only entrance, from the South Strand.");
      M("Cairn Hill Summit", IslandLayout.CairnSummit, "92 m. Wireless mast and hut.");
      M("Gannet Head", IslandLayout.GannetHead, "Always out of the beam (Cairn Hill's lee).");
      M("Village", IslandLayout.Village, "Fishing village at the head of the harbour inlet. Opens D2.");
      M("Chapel", IslandLayout.Chapel, "Lockable refuge. Sea window faces west down the inlet.");
      M("Village Well", IslandLayout.Well, "Storm drain to the cistern (N4).");
      M("Quay", IslandLayout.Quay, "Head of the harbour inlet.");
      M("Harbour Inlet Mouth", IslandLayout.InletMouth, "Black Harbour itself. The Teeth outside.");
      M("Beacon Ring", IslandLayout.BeaconRing, "Landmark. Wreckers' fire baskets: Lampwight lure, small Regard bump.");
      M("Gull Cliffs Rope (top)", IslandLayout.GullRopeTop, "850 m from the tower: always dark.");
      M("Gull Cliffs Rope (foot)", IslandLayout.GullRopeFoot);
      M("South Strand", IslandLayout.SouthStrand, "Floods above +1.0 m.");
      M("Skerry Point", IslandLayout.SkerryPoint);
      M("The Undercliff", IslandLayout.Undercliff, "Shingle; floods above +1.0 m.");
      M("Sea Outfall", IslandLayout.SeaOutfall, "Cistern outfall; floods above +1.0 m.");
      M("Reef Walk (start)", IslandLayout.ReefWalk[0], "Needs tide below -1.0 m (wading -1.4 to -1.0).");
      M("Wreck of the Aurelia", IslandLayout.Aurelia, "Opens N3.", 9f);
      M("The Sounding", IslandLayout.Sounding, "Reachable only by the causeway under a held N beam (N6).", 45f);
      M("Sounding Door (flooded)", IslandLayout.SoundingDoor, "End of the tunnels' north branch. Never passable.");
      M("Cistern (underground)", IslandLayout.Cistern, "Below the Moss. Drowned active here by day.");
    }

    // ------------------------------------------------------------------ legacy objects

    /// <summary>
    /// Moves the hand-built objects of the old draft island into the new layout. Idempotent: running it twice changes nothing.
    /// </summary>
    public static void MoveLegacyObjectsToLayout()
    {
      var buildings = FindRoot(BuildingsRootName)?.transform;
      if (buildings == null)
      {
        Debug.LogWarning("[IslandBuilder] No buildings root found; nothing moved.");
        return;
      }

      // headland cluster: keep relative layout, put the tower base on the origin at 38 m
      var lighthouse = buildings.Find("LIGHTHOUSE");
      if (lighthouse)
      {
        var delta = new Vector3(0f, 38f, 0f) - lighthouse.position;
        lighthouse.position += delta;
        Shift(buildings.Find("Generator_Building"), delta);
        Shift(buildings.Find("Keepers_Cottage"), delta);
        Shift(FindRoot("===== ENVIRONMENT =====")?.transform.Find("CliffSign"), delta);
      }

      // dock -> the Landing, pointing out of the cove (south-east); the player and camera ride along
      var dock = buildings.Find("Dock");
      if (dock)
      {
        var riders = new List<Transform>();
        var playerRoot = FindRoot("===== PLAYER ======")?.transform;
        if (playerRoot) riders.Add(playerRoot.Find("PLAYER_real"));
        riders.Add(FindRoot("Camera")?.transform);
        MoveWithRiders(dock, new Vector3(-82.3f, -2.6f, -157.7f), Quaternion.Euler(0f, 135f, 0f), riders);
      }

      // storage shed -> oil house
      var shed = buildings.Find("StorageShed");
      if (shed)
      {
        var riders = new List<Transform> { FindRoot("===== PLAYER ======")?.transform.Find("PLAYER_test") };
        MoveWithRiders(shed, Ground(IslandLayout.OilHouse), shed.rotation, riders);
      }

      // water at mean sea level
      var terrainRoot = FindRoot(TerrainRootName)?.transform;
      if (terrainRoot)
        foreach (var name in new[] { "WATER", "WaterPlane", "NavMeshModifier" })
        {
          var t = terrainRoot.Find(name);
          if (t) t.position = new Vector3(t.position.x, 0f, t.position.z);
        }
    }

    static void Shift(Transform t, Vector3 delta)
    {
      if (t) t.position += delta;
    }

    static void MoveWithRiders(Transform anchor, Vector3 position, Quaternion rotation, List<Transform> riders)
    {
      var poses = riders.Where(r => r).Select(r =>
        (r, anchor.InverseTransformPoint(r.position), Quaternion.Inverse(anchor.rotation) * r.rotation)).ToList();
      anchor.SetPositionAndRotation(position, rotation);
      foreach (var (r, localPos, localRot) in poses)
        r.SetPositionAndRotation(anchor.TransformPoint(localPos), anchor.rotation * localRot);
    }

    // ------------------------------------------------------------------ preview

    /// <summary>Writes a top-down shaded preview of the built terrain (4 m per pixel) to a PNG.</summary>
    public static void ExportPreview(string path)
    {
      const float step = 4f;
      int w = (int)(Tiles * TileSize / step), h = w;
      var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
      var terrains = Terrain.activeTerrains;
      float SampleH(float x, float z)
      {
        foreach (var t in terrains)
        {
          var p = t.transform.position;
          var size = t.terrainData.size;
          if (x >= p.x && x <= p.x + size.x && z >= p.z && z <= p.z + size.z)
            return t.SampleHeight(new Vector3(x, 0, z)) + p.y;
        }
        return MinY;
      }

      var hs = new float[w, h];
      for (int j = 0; j < h; j++)
      for (int i = 0; i < w; i++)
        hs[i, j] = SampleH(Origin.x + i * step, Origin.y + j * step);

      for (int j = 0; j < h; j++)
      for (int i = 0; i < w; i++)
      {
        float v = hs[i, j];
        float gx = (hs[Mathf.Min(i + 1, w - 1), j] - hs[Mathf.Max(i - 1, 0), j]) / (2 * step);
        float gz = (hs[i, Mathf.Min(j + 1, h - 1)] - hs[i, Mathf.Max(j - 1, 0)]) / (2 * step);
        float shade = Mathf.Clamp(0.75f + (-gx + gz) * 0.4f, 0.3f, 1.3f);
        Color c;
        if (v > 0f)
        {
          float t = Mathf.Clamp01(v / 95f);
          c = Color.Lerp(new Color(0.43f, 0.51f, 0.31f), new Color(0.78f, 0.75f, 0.67f), t) * shade;
          if (Mathf.Floor(v / 10f) != Mathf.Floor(hs[Mathf.Min(i + 1, w - 1), j] / 10f) ||
              Mathf.Floor(v / 10f) != Mathf.Floor(hs[i, Mathf.Min(j + 1, h - 1)] / 10f)) c *= 0.55f;
        }
        else
        {
          float d = Mathf.Clamp01(-v / 35f);
          c = Color.Lerp(new Color(0.27f, 0.55f, 0.67f), new Color(0.04f, 0.12f, 0.24f), d);
          if (v > -2f) c = new Color(0.75f, 0.7f, 0.55f);
        }
        tex.SetPixel(i, j, c);
      }

      // blockout objects as red dots
      var generated = FindRoot(TerrainRootName)?.transform.Find(GeneratedName);
      if (generated)
        foreach (var r in generated.GetComponentsInChildren<Renderer>())
        {
          var p = r.bounds.center;
          int i = Mathf.RoundToInt((p.x - Origin.x) / step), j = Mathf.RoundToInt((p.z - Origin.y) / step);
          if (i >= 0 && j >= 0 && i < w && j < h) tex.SetPixel(i, j, Color.red);
        }

      tex.Apply();
      System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
      Object.DestroyImmediate(tex);
      Debug.Log($"[IslandBuilder] Preview written to {path}");
    }

    // ------------------------------------------------------------------ helpers

    static Vector3 Ground(Vector2 p, float yOffset = 0f) => new(p.x, IslandHeightField.Height(p.x, p.y) + yOffset, p.y);

    static float Slope(Vector2 p)
    {
      float hx = IslandHeightField.Height(p.x + 3f, p.y) - IslandHeightField.Height(p.x - 3f, p.y);
      float hz = IslandHeightField.Height(p.x, p.y + 3f) - IslandHeightField.Height(p.x, p.y - 3f);
      return Mathf.Atan(Mathf.Sqrt(hx * hx + hz * hz) / 6f) * Mathf.Rad2Deg;
    }

    static List<Vector2> Resample(Vector2[] points, float spacing)
    {
      var result = new List<Vector2> { points[0] };
      for (int i = 0; i < points.Length - 1; i++)
      {
        float len = Vector2.Distance(points[i], points[i + 1]);
        int n = Mathf.Max(1, Mathf.RoundToInt(len / spacing));
        for (int k = 1; k <= n; k++) result.Add(Vector2.Lerp(points[i], points[i + 1], k / (float)n));
      }
      return result;
    }

    static Transform Group(Transform parent, string name)
    {
      var t = new GameObject(name).transform;
      t.SetParent(parent, false);
      return t;
    }

    static GameObject Prim(PrimitiveType type, Transform parent, string name, Vector3 position, Vector3 scale, Quaternion rotation,
      Material material, bool collider)
    {
      var go = GameObject.CreatePrimitive(type);
      go.name = name;
      go.transform.SetParent(parent, false);
      go.transform.SetPositionAndRotation(position, rotation);
      go.transform.localScale = scale;
      go.GetComponent<Renderer>().sharedMaterial = material;
      if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
      go.isStatic = true;
      return go;
    }

    static GameObject Box(Transform parent, string name, Vector3 centre, Vector3 size, float yaw, Material material, bool collider = true)
      => Prim(PrimitiveType.Cube, parent, name, centre, size, Quaternion.Euler(0f, yaw, 0f), material, collider);

    /// <summary>A box standing on the terrain at p, sunk slightly so it never floats on a slope.</summary>
    static GameObject BoxOnGround(Transform parent, string name, Vector2 p, Vector3 size, float yaw, Material material, float sink = 0.5f)
    {
      float lowest = float.MaxValue;
      var rot = Quaternion.Euler(0f, yaw, 0f);
      foreach (var corner in new[] { new Vector3(-1, 0, -1), new Vector3(1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, 1) })
      {
        var c = rot * Vector3.Scale(corner, size * 0.5f);
        lowest = Mathf.Min(lowest, IslandHeightField.Height(p.x + c.x, p.y + c.z));
      }
      float highest = Mathf.Max(lowest, IslandHeightField.Height(p.x, p.y));
      var centre = new Vector3(p.x, lowest - sink + (size.y + (highest - lowest)) / 2f, p.y);
      return Box(parent, name, centre, new Vector3(size.x, size.y + (highest - lowest) + sink, size.z), yaw, material);
    }

    static GameObject Cylinder(Transform parent, string name, Vector3 bottom, float diameter, float height, Material material,
      bool collider = true)
      => Prim(PrimitiveType.Cylinder, parent, name, bottom + Vector3.up * (height / 2f), new Vector3(diameter, height / 2f, diameter),
        Quaternion.identity, material, collider);

    /// <summary>A box spanning from a to b (centre line), width across, thickness up.</summary>
    static GameObject Beam(Transform parent, string name, Vector3 a, Vector3 b, float width, float thickness, Material material,
      bool collider = true)
    {
      var dir = b - a;
      return Prim(PrimitiveType.Cube, parent, name, (a + b) / 2f, new Vector3(width, thickness, dir.magnitude),
        Quaternion.LookRotation(dir, Vector3.up), material, collider);
    }

    static Material LoadOrCreateMaterial(string name, string shaderName, Color color)
    {
      string path = $"{MaterialFolder}/{name}.mat";
      var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
      var shader = Shader.Find(shaderName ?? "Universal Render Pipeline/Lit");
      if (shader == null) throw new Exception($"Shader not found: {shaderName ?? "Universal Render Pipeline/Lit"}");
      if (mat == null)
      {
        mat = new Material(shader);
        AssetDatabase.CreateAsset(mat, path);
      }
      mat.shader = shader;
      if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
      if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.1f);
      mat.enableInstancing = true;
      EditorUtility.SetDirty(mat);
      return mat;
    }

    static GameObject FindRoot(string name)
      => SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == name);

    static void EnsureFolder(string path)
    {
      if (AssetDatabase.IsValidFolder(path)) return;
      int slash = path.LastIndexOf('/');
      string parent = path.Substring(0, slash);
      EnsureFolder(parent);
      AssetDatabase.CreateFolder(parent, path.Substring(slash + 1));
    }

    static string GetArg(string name)
    {
      var args = System.Environment.GetCommandLineArgs();
      int i = Array.IndexOf(args, name);
      return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
  }
}
