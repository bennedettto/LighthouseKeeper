using UnityEngine;

namespace LighthouseKeeper.Power
{
  // Hold to turn a chamber's valve: its needle moves back towards the middle of the green band
  // and stops there.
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

      float before = Sim.GetChamberGauge(chamber);
      Sim.TrimValve(chamber, rate * Time.deltaTime);
      float moved = Sim.GetChamberGauge(chamber) - before;
      if (moved != 0f) wheelAngle += Mathf.Sign(moved) * wheelSpeed * Time.deltaTime;
    }

    protected override float HandleAngle => wheelAngle;
  }
}
