using UnityEngine;

namespace LighthouseKeeper.Power
{
  public class GeneratorStopSwitch : PowerControl
  {
    [SerializeField] float runningAngle = 0f;
    [SerializeField] float stoppedAngle = 60f;

    protected override void OnInteract()
    {
      if (Sim.GeneratorState == GeneratorState.Off) return;

      Sim.StopGenerator();
      PlayAt(clickSound);
    }

    protected override float HandleAngle => Sim.GeneratorState == GeneratorState.Off ? stoppedAngle : runningAngle;
  }
}
