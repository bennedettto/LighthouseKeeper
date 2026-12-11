using UnityEngine;

namespace LighthouseKeeper.Environment.Island
{
  /// <summary>
  /// Draws the eight 45° beam sectors and the Low / Full range rings around the tower (docs/terrain.md §6).
  /// Editor visualisation only; the gameplay safe zone is a separate system.
  /// </summary>
  public class BeamSectorGizmo : MonoBehaviour
  {
    public float lowRange = 300f;
    public float fullRange = 800f;
    public float drawHeight = 40f;
    public bool onlyWhenSelected = false;

    static readonly string[] SectorNames = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
    static readonly bool[] Seaward = { true, true, true, true, true, false, false, false };

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
      if (!onlyWhenSelected) Draw();
    }

    void OnDrawGizmosSelected()
    {
      if (onlyWhenSelected) Draw();
    }

    void Draw()
    {
      var c = new Vector3(transform.position.x, drawHeight, transform.position.z);
      Gizmos.color = new Color(1f, 0.75f, 0.2f, 0.9f);
      DrawRing(c, lowRange);
      DrawRing(c, fullRange);

      for (int i = 0; i < 8; i++)
      {
        // sector boundaries at 22.5° + k * 45° (bearing, clockwise from north = +Z)
        float boundary = (22.5f + i * 45f) * Mathf.Deg2Rad;
        Gizmos.color = new Color(1f, 0.75f, 0.2f, 0.5f);
        Gizmos.DrawLine(c, c + new Vector3(Mathf.Sin(boundary), 0, Mathf.Cos(boundary)) * fullRange);

        float mid = i * 45f * Mathf.Deg2Rad;
        var labelPos = c + new Vector3(Mathf.Sin(mid), 0, Mathf.Cos(mid)) * (fullRange + 40f);
        UnityEditor.Handles.color = Seaward[i] ? new Color(0.4f, 0.8f, 1f) : new Color(0.6f, 1f, 0.5f);
        UnityEditor.Handles.Label(labelPos, SectorNames[i] + (Seaward[i] ? " (sea)" : " (land)"));
      }
    }

    static void DrawRing(Vector3 c, float r)
    {
      const int n = 128;
      var prev = c + new Vector3(0, 0, r);
      for (int i = 1; i <= n; i++)
      {
        float a = i / (float)n * Mathf.PI * 2f;
        var p = c + new Vector3(Mathf.Sin(a) * r, 0, Mathf.Cos(a) * r);
        Gizmos.DrawLine(prev, p);
        prev = p;
      }
    }
#endif
  }
}
