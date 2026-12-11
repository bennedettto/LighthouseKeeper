using UnityEngine;

namespace LighthouseKeeper.Power
{
  // A switch on the lighthouse breaker board, or the main breaker in the generator building.
  public class BreakerSwitch : PowerControl
  {
    [SerializeField] bool isMainBreaker;
    [SerializeField] Circuit circuit;
    [SerializeField] float onAngle = -45f;
    [SerializeField] float offAngle = 45f;

    bool IsOn => isMainBreaker ? Sim.MainBreakerOn : Sim.IsSwitchOn(circuit);

    protected override void OnInteract()
    {
      bool latched;
      if (isMainBreaker)
      {
        Sim.SetMainBreaker(!Sim.MainBreakerOn);
        latched = true;
      }
      else
      {
        latched = Sim.SetSwitch(circuit, !Sim.IsSwitchOn(circuit));
      }

      PlayAt(latched ? clickSound : refusedSound);
    }

    protected override float HandleAngle => IsOn ? onAngle : offAngle;
  }
}
