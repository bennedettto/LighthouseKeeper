using UnityEngine;

namespace LighthouseKeeper.EditorTools.Island
{
  /// <summary>
  /// Procedural height function for Black Harbour Isle, driven by <see cref="IslandLayout"/>.
  /// Heights are metres relative to mean sea level. Deterministic: same input, same island.
  /// </summary>
  public static class IslandHeightField
  {
    public struct Sample
    {
      public float Height;
      /// <summary>Signed distance to the waterline: positive on land, negative at sea.</summary>
      public float CoastDistance;
      public float BeachWidth;
      public float GillDistance;
      public float GillHalfWidth;
      public bool IsTeeth;
    }

    const float ShoreTop = 2.4f;

    public static float Height(float x, float z) => Evaluate(x, z).Height;

    public static Sample Evaluate(float x, float z)
    {
      var s = new Sample();
      CoastField(x, z, out float sd, out float bw, out float cw);
      s.CoastDistance = sd;
      s.BeachWidth = bw;

      float p = Plateau(x, z);

      // building pads
      foreach (var (centre, radius, target) in IslandLayout.Pads)
      {
        float t = float.IsNaN(target) ? Plateau(centre.x, centre.y) : target;
        float w = Smooth(radius * 1.8f, radius, Vector2.Distance(new Vector2(x, z), centre));
        p += (t - p) * w;
      }

      // the Gill: dry cleft, 15 m below the plateau, ramping to sea level over its last ~90 m
      PolylineDistance(x, z, IslandLayout.Gill, out float dg, out float tg);
      float pinch = Mathf.Lerp(0.6f, 1f, Smooth(10f, 70f, Vector2.Distance(new Vector2(x, z), IslandLayout.GillBridge)));
      float halfWidth = (7f + 4f * Mathf.Sin(tg * 9f)) * pinch;
      float floor = Mathf.Max(0.8f, Mathf.Min(p - 15f, 0.8f + (1f - tg) * 200f));
      float wall = Smooth(halfWidth + 3f, halfWidth, dg);
      if (floor < p) p += (floor - p) * wall;
      s.GillDistance = dg;
      s.GillHalfWidth = halfWidth;

      float h;
      if (sd >= 0f)
      {
        // land: shore band, then cliff face, then plateau
        float shore = 0.3f + (ShoreTop - 0.3f) * Mathf.Clamp01(sd / Mathf.Max(bw, 1e-3f));
        float cliffT = Smooth(0f, 1f, (sd - bw) / Mathf.Max(cw, 1f));
        float baseH = bw > 0.5f ? ShoreTop : 0.3f;
        h = sd < bw ? shore : baseH + (p - baseH) * cliffT;
      }
      else
      {
        float e = -sd;
        h = -(1f + 34f * (1f - Mathf.Exp(-e / 110f)));
        float beachy = Mathf.Clamp01(bw / 20f);
        h *= 1f - 0.4f * beachy * Smooth(90f, 0f, e);

        // the Teeth: reef patches 30-280 m offshore, awash at mean sea level
        float n = Fbm(x, z, 45f, 51, 3);
        float band = Smooth(30f, 60f, e) * Smooth(280f, 200f, e);
        if (band > 0f && n > 0.64f)
        {
          float teeth = -4f + 4.3f * Mathf.Clamp01((n - 0.64f) / 0.12f);
          float t = teeth * band + h * (1f - band);
          if (t > h) { h = t; s.IsTeeth = true; }
        }

        // keep the harbour inlet and the Landing approach navigable
        ClearChannel(x, z, new Vector2(-950, 10), 90f, ref h);
        ClearChannel(x, z, new Vector2(-1060, 5), 70f, ref h);
        ClearChannel(x, z, new Vector2(-70, -190), 60f, ref h);

        // Reef Walk to the Aurelia: flat reef at -1.35 m
        PolylineDistance(x, z, IslandLayout.ReefWalk, out float dr, out _);
        h = Mathf.Max(h, dr < 6f ? -1.35f : -1.35f - (dr - 6f) * 0.8f);

        // causeway bed: shallow line from the North Strand to the Sounding
        PolylineDistance(x, z, IslandLayout.Causeway, out float dc, out _);
        h = Mathf.Max(h, -3.5f - Mathf.Max(dc - 4f, 0f) * 0.6f);
      }

      // shoulder of seabed around the Sounding's stack
      float rs = Mathf.Sqrt(Sq((x - IslandLayout.Sounding.x) / 1.2f) + Sq(z - IslandLayout.Sounding.y));
      h = Mathf.Max(h, -2f - Mathf.Max(rs - 40f, 0f) * 0.4f);

      // ramps cut into the cliffs (Strand Path)
      foreach (var ramp in IslandLayout.Ramps)
      {
        PolylineDistance(x, z, ramp.Points, out float d, out float t);
        if (d > ramp.HalfWidth + 4f) continue;
        float rh = Mathf.Lerp(ramp.StartHeight, ramp.EndHeight, t);
        h += (rh - h) * Smooth(ramp.HalfWidth + 4f, ramp.HalfWidth, d);
      }

      s.Height = h;
      return s;
    }

    /// <summary>Plateau elevation before coast, Gill and pads: tilts up to the north and west, Cairn Hill, Gannet Head.</summary>
    public static float Plateau(float x, float z)
    {
      float h = 28f + 12f * Smooth(-500f, 500f, z);
      h += 15f * Smooth(-700f, -1050f, x);
      float cairn = 53f * Mathf.Exp(-(Sq(x + 425f) + Sq(z - 425f)) / (2f * 150f * 150f));
      float gannet = 32f * Mathf.Exp(-(Sq(x + 380f) + Sq(z - 640f)) / (2f * 75f * 75f));
      h += Mathf.Max(cairn, gannet);
      h += 6f * (Fbm(x, z, 260f, 11, 4) - 0.5f) + 2.5f * (Fbm(x, z, 60f, 23, 4) - 0.5f);

      // headland plateau
      float r = Mathf.Sqrt(x * x + z * z);
      h += (38f - h) * Smooth(170f, 90f, r);
      // the Moss: peat hollow over the cistern
      r = Mathf.Sqrt(Sq(x - IslandLayout.TheMoss.x) + Sq(z - IslandLayout.TheMoss.y));
      h += (20f - h) * Smooth(130f, 50f, r) * 0.9f;
      // village bowl around the inlet head
      r = Mathf.Sqrt(Sq(x + 800f) + Sq(z - 15f));
      float hv = 2.5f + 24f * Smooth(15f, 170f, r);
      h += (hv - h) * Smooth(330f, 170f, r);
      return h;
    }

    // ---------------------------------------------------------------- helpers

    static void ClearChannel(float x, float z, Vector2 c, float r, ref float h)
    {
      float w = Smooth(r, r * 0.6f, Vector2.Distance(new Vector2(x, z), c));
      h += (Mathf.Min(h, -4f) - h) * w;
    }

    static void CoastField(float px, float pz, out float signedDistance, out float beachWidth, out float cliffWidth)
    {
      var coast = IslandLayout.Coast;
      int n = coast.Length;
      float best = float.MaxValue;
      beachWidth = 0; cliffWidth = 0;
      bool inside = false;
      for (int i = 0; i < n; i++)
      {
        var a = coast[i];
        var b = coast[(i + 1) % n];
        float d = SegmentDistance(px, pz, a.X, a.Z, b.X, b.Z, out float t);
        if (d < best)
        {
          best = d;
          beachWidth = a.BeachWidth + (b.BeachWidth - a.BeachWidth) * t;
          cliffWidth = a.CliffWidth + (b.CliffWidth - a.CliffWidth) * t;
        }
        if ((a.Z > pz) != (b.Z > pz) && px < (b.X - a.X) * (pz - a.Z) / (b.Z - a.Z + 1e-9f) + a.X)
          inside = !inside;
      }
      signedDistance = inside ? best : -best;
    }

    public static void PolylineDistance(float px, float pz, Vector2[] pts, out float distance, out float along)
    {
      distance = float.MaxValue;
      along = 0;
      float total = 0;
      for (int i = 0; i < pts.Length - 1; i++) total += Vector2.Distance(pts[i], pts[i + 1]);
      float acc = 0;
      for (int i = 0; i < pts.Length - 1; i++)
      {
        float len = Vector2.Distance(pts[i], pts[i + 1]);
        float d = SegmentDistance(px, pz, pts[i].x, pts[i].y, pts[i + 1].x, pts[i + 1].y, out float t);
        if (d < distance)
        {
          distance = d;
          along = (acc + t * len) / total;
        }
        acc += len;
      }
    }

    static float SegmentDistance(float px, float pz, float ax, float az, float bx, float bz, out float t)
    {
      float vx = bx - ax, vz = bz - az;
      float l2 = vx * vx + vz * vz;
      t = Mathf.Clamp01(((px - ax) * vx + (pz - az) * vz) / l2);
      float dx = px - (ax + t * vx), dz = pz - (az + t * vz);
      return Mathf.Sqrt(dx * dx + dz * dz);
    }

    public static float Smooth(float e0, float e1, float x)
    {
      float t = Mathf.Clamp01((x - e0) / (e1 - e0));
      return t * t * (3f - 2f * t);
    }

    static float Sq(float v) => v * v;

    static float Hash(long ix, long iz, int seed)
    {
      unchecked
      {
        uint h = (uint)ix * 374761393u + (uint)iz * 668265263u + (uint)seed * 982451653u;
        h = (h ^ (h >> 13)) * 1274126177u;
        return ((h ^ (h >> 16)) & 0xffffff) / (float)0xffffff;
      }
    }

    static float ValueNoise(float x, float z, float scale, int seed)
    {
      float fx = x / scale, fz = z / scale;
      long ix = (long)Mathf.Floor(fx), iz = (long)Mathf.Floor(fz);
      float tx = fx - ix, tz = fz - iz;
      tx = tx * tx * (3 - 2 * tx);
      tz = tz * tz * (3 - 2 * tz);
      float a = Hash(ix, iz, seed), b = Hash(ix + 1, iz, seed), c = Hash(ix, iz + 1, seed), d = Hash(ix + 1, iz + 1, seed);
      float ab = a + (b - a) * tx, cd = c + (d - c) * tx;
      return ab + (cd - ab) * tz;
    }

    public static float Fbm(float x, float z, float scale, int seed, int octaves)
    {
      float sum = 0, amp = 1, total = 0;
      for (int o = 0; o < octaves; o++)
      {
        sum += amp * ValueNoise(x, z, scale, seed + o);
        total += amp;
        amp *= 0.5f;
        scale *= 0.5f;
      }
      return sum / total;
    }
  }
}
