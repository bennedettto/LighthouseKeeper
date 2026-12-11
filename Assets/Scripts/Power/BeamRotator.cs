using UnityEngine;

namespace LighthouseKeeper.Power
{
  // Turns the lens carriage. Sweep: round and round while the rotation motor runs.
  // Hold: the motor brings the beam round to the held sector, then stops.
  // No power or a burnt motor: the carriage stays where it is.
  public class BeamRotator : MonoBehaviour
  {
    [Tooltip("Degrees per second. 12 = one turn every 30 s, as the readme's Sweep.")]
    [SerializeField] float sweepSpeed = 12f;
    [Tooltip("Yaw, in degrees, at which the beam points north (sector N). +Z is north, bearings run clockwise.")]
    [SerializeField] float northYaw = 0f;

    void Update()
    {
      PowerPlant plant = PowerPlant.Instance;
      if (plant == null) return;

      PowerSimulation sim = plant.Simulation;
      if (!sim.CanTurnCarriage) return;

      float step = sweepSpeed * Time.deltaTime;
      Vector3 euler = transform.eulerAngles;

      if (sim.RotationMode == RotationMode.Sweep)
        euler.y += step;
      else
        euler.y = Mathf.MoveTowardsAngle(euler.y, northYaw + 45f * (int)sim.HeldSector, step);

      transform.eulerAngles = euler;
    }
  }
}
