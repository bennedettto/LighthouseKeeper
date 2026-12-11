using UnityEngine;

namespace LighthouseKeeper.Power
{
  // Hold to fill the three chambers; release once all three are lit.
  public class GeneratorIgniteButton : PowerControl
  {
    [SerializeField] float pressedAngle = 15f;

    protected override void OnPress() => Sim.BeginIgnition();
    protected override void OnRelease() => Sim.ReleaseIgnition();

    protected override float HandleAngle => Sim.GeneratorState == GeneratorState.Igniting ? pressedAngle : 0f;
  }
}
