using LighthouseKeeper.GameStates;
using UnityEngine;

namespace LighthouseKeeper.Power
{
  // One of the two scripted damaging strikes. Fire it from an Invoker (or the weather director, #4).
  // Each strike happens once per game: later calls do nothing.
  public class LightningStrikeInvokable : InvokableBehaviour
  {
    enum Target
    {
      Lighthouse,        // burns out the rotation motor
      GeneratorBuilding, // trips the main breaker
    }

    [SerializeField] Target target;
    [SerializeField] AudioClip strikeSound;

    string OnceKey => target == Target.Lighthouse ? "lightning.struckLighthouse" : "lightning.struckGenerator";

    public override void Invoke()
    {
      if (GameState.Get(OnceKey) != 0) return;

      PowerSimulation sim = PowerPlant.Instance.Simulation;
      if (target == Target.Lighthouse) sim.StrikeLighthouse();
      else sim.StrikeGeneratorBuilding();

      GameState.Set(OnceKey, 1);
      if (strikeSound != null) AudioSource.PlayClipAtPoint(strikeSound, transform.position);
    }
  }
}
