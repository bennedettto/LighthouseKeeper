using LighthouseKeeper.GameStates;
using UnityEngine;

namespace LighthouseKeeper.Power
{
  // Hold to repair the rotation motor after the lighthouse strike. Letting go starts the repair
  // over. Needs the tools by default.
  public class RotationMotorRepair : PowerControl
  {
    [SerializeField] Condition requires = new Condition { key = "item.tools", value = 1 };
    [Tooltip("Real seconds of holding.")]
    [SerializeField] float duration = 6f;
    [SerializeField] AudioSource workingLoop;

    float progress;
    bool working;

    protected override void OnPress()
    {
      if (!Sim.RotationMotorBurnt) return;
      if (!requires.IsMet())
      {
        PlayAt(refusedSound);
        return;
      }

      working = true;
      if (workingLoop != null) workingLoop.Play();
    }

    protected override void OnRelease() => StopWorking();

    void OnDisable() => StopWorking();

    void StopWorking()
    {
      working = false;
      progress = 0f;
      if (workingLoop != null) workingLoop.Stop();
    }

    void Update()
    {
      if (!working) return;

      progress += Time.deltaTime;
      if (progress < duration) return;

      Sim.RepairRotationMotor();
      StopWorking();
      PlayAt(clickSound);
    }
  }
}
