using UnityEngine;

namespace LighthouseKeeper.Power
{
  // Needle of one chamber gauge. Paint the dial so its bands line up with the PowerSettings
  // (green band, amber either side, vent at the top).
  public class ChamberGauge : MonoBehaviour
  {
    [SerializeField, Range(0, PowerSimulation.ChamberCount - 1)] int chamber;
    [SerializeField] Transform needle;
    [Tooltip("Needle angle (local Z) at reading 0 and at reading 1.")]
    [SerializeField] float emptyAngle = 120f;
    [SerializeField] float fullAngle = -120f;
    [SerializeField] float needleSpeed = 10f;
    [Tooltip("Optional lamp that glows while the chamber is lit.")]
    [SerializeField] GameObject litLamp;

    float reading;

    void Update()
    {
      PowerPlant plant = PowerPlant.Instance;
      if (plant == null) return;

      float target = Mathf.Clamp01(plant.Simulation.GetChamberGauge(chamber));
      reading = Mathf.Lerp(reading, target, 1f - Mathf.Exp(-needleSpeed * Time.deltaTime));

      Transform t = needle != null ? needle : transform;
      t.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(emptyAngle, fullAngle, reading));

      if (litLamp != null) litLamp.SetActive(plant.Simulation.IsChamberLit(chamber));
    }
  }
}
