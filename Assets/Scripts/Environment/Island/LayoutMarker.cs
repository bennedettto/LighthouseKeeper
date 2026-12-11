using UnityEngine;

namespace LighthouseKeeper.Environment.Island
{
  /// <summary>
  /// Editor-visible label for a named place from docs/terrain.md. Draws a pole and its name; no runtime cost.
  /// </summary>
  public class LayoutMarker : MonoBehaviour
  {
    [TextArea] public string note;
    public Color color = new Color(1f, 0.85f, 0.2f);
    public float poleHeight = 6f;

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
      var p = transform.position;
      Gizmos.color = color;
      Gizmos.DrawLine(p, p + Vector3.up * poleHeight);
      Gizmos.DrawWireSphere(p + Vector3.up * poleHeight, 0.6f);
      UnityEditor.Handles.color = color;
      UnityEditor.Handles.Label(p + Vector3.up * (poleHeight + 1.5f), name);
    }
#endif
  }
}
