using UnityEngine;

namespace LighthouseKeeper.Power
{
  // Hold to fill the three chambers; release once all three are lit.
  public class GeneratorIgniteButton : PowerControl
  {
    [SerializeField] float pressedAngle = 15f;

    // Refused when the generator already runs or the tank is dry: a dead click.
    protected override void OnPress()
    {
      if (!Sim.BeginIgnition()) PlayAt(refusedSound);
    }
    protected override void OnRelease() => Sim.ReleaseIgnition();

    protected override float HandleAngle => Sim.GeneratorState == GeneratorState.Igniting ? pressedAngle : 0f;
  }
}
