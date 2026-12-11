using UnityEngine;

namespace LighthouseKeeper.EditorTools.Island
{
  /// <summary>
  /// The island's layout as specified in docs/terrain.md. World metres: +X east, +Z north, Y = 0 at mean sea level,
  /// tower at the origin. Change the doc first, then this file, then rebuild (Lighthouse Keeper > Island > Rebuild Island).
  /// </summary>
  public static class IslandLayout
  {
    /// <summary>A coastline vertex at the waterline, with the shore band and cliff face widths inland from it.</summary>
    public readonly struct CoastPoint
    {
      public readonly float X, Z, BeachWidth, CliffWidth;
      public CoastPoint(float x, float z, float beachWidth, float cliffWidth)
      {
        X = x; Z = z; BeachWidth = beachWidth; CliffWidth = cliffWidth;
      }
    }

    /// <summary>A path cut into the terrain as an even ramp between two heights.</summary>
    public readonly struct Ramp
    {
      public readonly Vector2[] Points;
      public readonly float StartHeight, EndHeight, HalfWidth;
      public Ramp(float startHeight, float endHeight, float halfWidth, params Vector2[] points)
      {
        StartHeight = startHeight; EndHeight = endHeight; HalfWidth = halfWidth; Points = points;
      }
    }

    // ---------------------------------------------------------------- coastline (§3 map, closed polygon)
    public static readonly CoastPoint[] Coast =
    {
      // headland
      new(80, 20, 0, 10), new(60, 75, 0, 10), new(15, 110, 0, 12),
      // North Strand
      new(-20, 135, 25, 25), new(-60, 145, 25, 25), new(-110, 165, 5, 15),
      // the bight's west shore, under Cairn Hill
      new(-200, 230, 0, 12), new(-235, 300, 0, 10), new(-250, 400, 0, 10), new(-265, 520, 0, 10), new(-300, 630, 0, 10),
      // Gannet Head
      new(-360, 705, 0, 10), new(-430, 700, 0, 10),
      // north coast
      new(-560, 660, 0, 15), new(-700, 630, 0, 15), new(-880, 540, 0, 15), new(-1000, 440, 0, 15), new(-1070, 320, 0, 15),
      new(-1095, 170, 0, 15),
      // the harbour inlet ("Black Harbour"), village quay at its head
      new(-1105, 70, 0, 12), new(-1000, 60, 0, 15), new(-900, 55, 3, 15), new(-840, 50, 10, 18), new(-805, 38, 15, 20),
      new(-795, 10, 15, 20), new(-805, -18, 15, 20), new(-850, -32, 8, 18), new(-950, -40, 0, 15), new(-1105, -50, 0, 12),
      // west cliffs (Beacon Ring), south-west
      new(-1100, -180, 0, 12), new(-1070, -290, 0, 12), new(-990, -350, 0, 15), new(-900, -390, 0, 15),
      // Gull Cliffs, South Strand, Gill mouth, Skerry Point
      new(-800, -425, 0, 10), new(-730, -455, 6, 8), new(-650, -475, 8, 10), new(-600, -495, 10, 10), new(-500, -515, 8, 10),
      new(-400, -530, 8, 10), new(-320, -570, 10, 12), new(-260, -605, 15, 10), new(-210, -590, 15, 10), new(-185, -520, 15, 12),
      // the Undercliff
      new(-170, -450, 18, 12), new(-160, -370, 18, 12), new(-150, -290, 18, 12), new(-140, -210, 18, 12),
      // the Landing cove
      new(-130, -175, 25, 12), new(-110, -162, 30, 10), new(-85, -150, 25, 10), new(-65, -120, 5, 10),
      // headland south face
      new(-20, -85, 0, 10), new(30, -55, 0, 10), new(70, -20, 0, 10),
    };

    // ---------------------------------------------------------------- features
    public static readonly Vector2[] Gill =
    {
      new(-240, 290), new(-300, 180), new(-360, 40), new(-395, -40), new(-450, -180), new(-520, -330), new(-600, -492),
    };

    public static readonly Vector2[] ReefWalk = { new(-165, -360), new(-90, -480) };
    public static readonly Vector2[] Causeway = { new(-40, 140), new(-20, 440) };

    public static readonly Ramp[] Ramps =
    {
      // Strand Path: headland (38 m) down to the North Strand
      new(38f, 1.5f, 2.5f, new Vector2(-5, 45), new Vector2(-22, 95), new Vector2(-38, 132)),
    };

    /// <summary>Flattened building pads: centre, radius, target height (NaN = keep the natural height at the centre).</summary>
    public static readonly (Vector2 centre, float radius, float height)[] Pads =
    {
      (new Vector2(0, 0), 55f, 38f),                // headland: tower, engine house, cottage
      (new Vector2(-360, -80), 25f, float.NaN),     // oil house yard
      (new Vector2(-180, -50), 8f, float.NaN),      // platelayer's hut
      (new Vector2(-200, -120), 10f, float.NaN),    // Surge Memorial
      (new Vector2(-1050, -200), 14f, float.NaN),   // Beacon Ring
      (new Vector2(-365, 415), 10f, float.NaN),     // wireless hut
      (new Vector2(-785, 95), 16f, float.NaN),      // chapel
    };

    /// <summary>Paths painted onto the terrain (splat only, no carving).</summary>
    public static readonly Vector2[][] Paths =
    {
      // clifftop path, tower to oil house, past the Surge Memorial
      new Vector2[] { new(-20, -20), new(-90, -75), new(-200, -112), new(-280, -95), new(-350, -85) },
      // oil house - Gill bridge - village
      new Vector2[] { new(-360, -80), new(-380, -45), new(-390, -30), new(-402, -14), new(-480, 0), new(-600, 18), new(-700, 30), new(-775, 35) },
      // bridge - Cairn Hill - Gannet Head
      new Vector2[] { new(-402, -14), new(-430, 80), new(-440, 200), new(-430, 330), new(-420, 415), new(-400, 560), new(-380, 680) },
      // village - Beacon Ring
      new Vector2[] { new(-790, -40), new(-850, -90), new(-950, -150), new(-1040, -195) },
      // village - Gull Cliffs top
      new Vector2[] { new(-780, -40), new(-760, -200), new(-740, -330), new(-730, -438) },
      // village lanes: quay - well - chapel
      new Vector2[] { new(-790, 20), new(-760, 60), new(-785, 95) },
      new Vector2[] { new(-790, 20), new(-780, -40) },
      // Strand Path
      new Vector2[] { new(0, 30), new(-5, 45), new(-22, 95), new(-38, 132) },
      // tramway bed
      new Vector2[] { new(-15, -25), new(-100, -65), new(-180, -58), new(-270, -72), new(-345, -80) },
    };

    public static readonly Vector2[] Tramway = { new(-15, -25), new(-100, -65), new(-180, -58), new(-270, -72), new(-345, -80) };

    // ---------------------------------------------------------------- named places (§4)
    public static readonly Vector2 Tower = new(0, 0);
    public static readonly Vector2 Landing = new(-110, -130);
    public static readonly Vector2 OilHouse = new(-360, -80);
    public static readonly Vector2 Cistern = new(-250, -10);
    public static readonly Vector2 CairnSummit = new(-425, 425);
    public static readonly Vector2 WirelessHut = new(-365, 415);
    public static readonly Vector2 Mast = new(-395, 430);
    public static readonly Vector2 Village = new(-780, 40);
    public static readonly Vector2 Chapel = new(-785, 95);
    public static readonly Vector2 Well = new(-760, 60);
    public static readonly Vector2 Quay = new(-792, 10);
    public static readonly Vector2 Aurelia = new(-90, -480);
    public static readonly Vector2 Sounding = new(-20, 440);
    public static readonly Vector2 NorthStrand = new(-40, 140);
    public static readonly Vector2 SoundingDoor = new(-50, 150);
    public static readonly Vector2 GannetHead = new(-380, 690);
    public static readonly Vector2 GullRopeTop = new(-730, -440);
    public static readonly Vector2 GullRopeFoot = new(-730, -450);
    public static readonly Vector2 SkerryPoint = new(-260, -590);
    public static readonly Vector2 GillBridge = new(-390, -30);
    public static readonly Vector2 GillMouth = new(-600, -485);
    public static readonly Vector2 SeaOutfall = new(-150, -300);
    public static readonly Vector2 PlatelayersHut = new(-180, -50);
    public static readonly Vector2 SurgeMemorial = new(-200, -120);
    public static readonly Vector2 BeaconRing = new(-1050, -200);
    public static readonly Vector2 TheMoss = new(-240, -20);
    public static readonly Vector2 Undercliff = new(-158, -330);
    public static readonly Vector2 SouthStrand = new(-450, -515);
    public static readonly Vector2 InletMouth = new(-1100, 10);
    public static readonly Vector2 LiftFoot = new(-93, -129);
    public static readonly Vector2 LiftTop = new(-82, -114);

    /// <summary>Saltmere, 9 km on bearing 250°.</summary>
    public static Vector2 Saltmere => new(Mathf.Sin(250f * Mathf.Deg2Rad) * 9000f, Mathf.Cos(250f * Mathf.Deg2Rad) * 9000f);
  }
}
