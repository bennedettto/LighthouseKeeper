using System;
using UnityEngine;

namespace LighthouseKeeper.Power
{
  // A lever or dial on the Light Console (watch room) or in the lantern room. Both places set the
  // same values. Mechanical: works without power.
  public class LightControl : PowerControl
  {
    enum Setting
    {
      Intensity,  // cycles Dark -> Low -> Full -> Dark
      Rotation,   // toggles Sweep / Hold
      HeldSector, // steps clockwise through the eight sectors
      Shutter,    // opens or closes one sector
    }

    [SerializeField] Setting setting;
    [Tooltip("Only for Shutter.")]
    [SerializeField] Sector sector;
    [Tooltip("Handle angle per step: intensity 0/1/2, rotation 0/1, sector 0-7, shutter open 0 / closed 1.")]
    [SerializeField] float degreesPerStep = 45f;

    protected override void OnInteract()
    {
      PowerSimulation sim = Sim;
      switch (setting)
      {
        case Setting.Intensity:
          sim.Intensity = (Intensity)(((int)sim.Intensity + 1) % 3);
          break;
        case Setting.Rotation:
          sim.RotationMode = sim.RotationMode == RotationMode.Sweep ? RotationMode.Hold : RotationMode.Sweep;
          break;
        case Setting.HeldSector:
          sim.HeldSector = (Sector)(((int)sim.HeldSector + 1) % 8);
          break;
        case Setting.Shutter:
          sim.SetShutter(sector, !sim.Beam.IsSectorOpen(sector));
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }

      PlayAt(clickSound);
    }

    protected override float HandleAngle => degreesPerStep * Step;

    int Step => setting switch
    {
      Setting.Intensity  => (int)Sim.Intensity,
      Setting.Rotation   => (int)Sim.RotationMode,
      Setting.HeldSector => (int)Sim.HeldSector,
      Setting.Shutter    => Sim.Beam.IsSectorOpen(sector) ? 0 : 1,
      _                  => 0,
    };
  }
}
