using UnityEngine;

namespace LighthouseKeeper.Power
{
  // Hold to turn a chamber's valve: its needle moves back towards the middle of the green band
  // and stops there. Turning it again re-rolls the chamber's drift, as the readme's upkeep asks.
  public class ChamberValve : PowerControl
  {
    [SerializeField, Range(0, PowerSimulation.ChamberCount - 1)] int chamber;
    [Tooltip("Gauge units per real second while held.")]
    [SerializeField] float rate = 0.15f;
    [Tooltip("Degrees the wheel turns per real second while held.")]
    [SerializeField] float wheelSpeed = 180f;

    bool turning;
    float wheelAngle;

    protected override void OnPress() => turning = true;
    protected override void OnRelease() => turning = false;

    void OnDisable() => turning = false;

    void Update()
    {
      if (!turning || PowerPlant.Instance == null) return;
      if (Sim.GeneratorState != GeneratorState.Running) return;

      PowerSettings settings = PowerPlant.Instance.Settings;
      float centre = 0.5f * (settings.greenLow + settings.greenHigh);
      float offset = centre - Sim.GetChamberGauge(chamber);
      if (Mathf.Approximately(offset, 0f)) return;

      float step = Mathf.Sign(offset) * Mathf.Min(Mathf.Abs(offset), rate * Time.deltaTime);
      Sim.TurnValve(chamber, step);
      wheelAngle += Mathf.Sign(step) * wheelSpeed * Time.deltaTime;
    }

    protected override float HandleAngle => wheelAngle;
  }
}
