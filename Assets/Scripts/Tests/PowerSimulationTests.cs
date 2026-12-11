using System.Collections.Generic;
using LighthouseKeeper.Power;
using NUnit.Framework;

namespace LighthouseKeeper.Tests
{
  public class PowerSimulationTests
  {
    const float Frame = 0.05f; // real seconds per simulated frame

    static PowerSimulation NewSimulation(float fuelLitres = 40f) =>
      new PowerSimulation(new PowerSettings(), seed: 1, fuelLitres: fuelLitres);

    // Holds the ignite button for `seconds` of real time, frame by frame.
    static void Hold(PowerSimulation sim, float seconds)
    {
      for (float t = 0; t < seconds; t += Frame) sim.Tick(Frame, 0f);
    }

    // Runs a clean ignition: hold until all three chambers are lit, then release.
    static PowerSimulation Running(PowerSimulation sim)
    {
      sim.BeginIgnition();
      Hold(sim, 3.0f);
      sim.ReleaseIgnition();
      Assert.That(sim.GeneratorState, Is.EqualTo(GeneratorState.Running), "test setup: ignition");
      return sim;
    }

    // Advances in-game time in small steps, as the driver does every frame.
    static void PassHours(PowerSimulation sim, float hours)
    {
      const float step = 0.01f;
      for (float h = 0; h < hours - step / 2; h += step) sim.Tick(0f, step);
    }

    // Turns each chamber valve until its needle sits in the middle of the green band.
    static void CentreValves(PowerSimulation sim)
    {
      for (int i = 0; i < PowerSimulation.ChamberCount; i++)
        sim.TurnValve(i, 0.6f - sim.GetChamberGauge(i));
    }

    [Test]
    public void Generator_starts_when_released_with_all_three_chambers_lit()
    {
      var sim = NewSimulation();

      Assert.That(sim.BeginIgnition(), Is.True);
      Hold(sim, 3.5f);
      sim.ReleaseIgnition();

      Assert.That(sim.GeneratorState, Is.EqualTo(GeneratorState.Running));
    }

    [Test]
    public void Releasing_before_the_last_chamber_is_lit_fails_the_ignition()
    {
      var sim = NewSimulation();

      sim.BeginIgnition();
      Hold(sim, 2.0f);
      sim.ReleaseIgnition();

      Assert.That(sim.GeneratorState, Is.EqualTo(GeneratorState.Off));
      for (int i = 0; i < PowerSimulation.ChamberCount; i++)
        Assert.That(sim.GetChamberGauge(i), Is.Zero);
      Assert.That(sim.BeginIgnition(), Is.True, "the player can try again straight away");
    }

    [Test]
    public void Generator_cannot_be_ignited_with_an_empty_tank()
    {
      var sim = NewSimulation(fuelLitres: 0f);

      Assert.That(sim.BeginIgnition(), Is.False);
      Assert.That(sim.GeneratorState, Is.EqualTo(GeneratorState.Off));
    }

    [Test]
    public void Holding_too_long_vents_a_chamber_and_fails_the_ignition()
    {
      var sim = NewSimulation();

      sim.BeginIgnition();
      Hold(sim, 4.8f);

      Assert.That(sim.GeneratorState, Is.EqualTo(GeneratorState.Off));
      for (int i = 0; i < PowerSimulation.ChamberCount; i++)
        Assert.That(sim.GetChamberGauge(i), Is.Zero);
    }
  
    [Test]
    public void A_running_generator_with_no_load_idles_at_half_a_litre_per_hour()
    {
      var sim = Running(NewSimulation(fuelLitres: 40f));

      PassHours(sim, 2f);

      Assert.That(sim.FuelLitres, Is.EqualTo(39f).Within(0.01f));
    }
  
    [Test]
    public void Generator_stalls_when_the_tank_runs_dry()
    {
      var sim = Running(NewSimulation(fuelLitres: 0.5f));

      PassHours(sim, 2f);

      Assert.That(sim.GeneratorState, Is.EqualTo(GeneratorState.Off));
      Assert.That(sim.FuelLitres, Is.Zero);
      Assert.That(sim.BeginIgnition(), Is.False);
    }
  
    //        lamp   intensity        rotation motor  mode                aux  L/h
    [TestCase(true,  Intensity.Full,  false, RotationMode.Sweep, 0, 2.0f)]
    [TestCase(true,  Intensity.Low,   false, RotationMode.Sweep, 0, 1.0f)]
    [TestCase(true,  Intensity.Dark,  false, RotationMode.Sweep, 0, 0.5f)]  // idle
    [TestCase(true,  Intensity.Full,  true,  RotationMode.Sweep, 0, 4.0f)]
    [TestCase(true,  Intensity.Full,  true,  RotationMode.Hold,  0, 2.0f)]  // motor stopped
    [TestCase(true,  Intensity.Full,  false, RotationMode.Sweep, 1, 2.5f)]
    [TestCase(true,  Intensity.Full,  false, RotationMode.Sweep, 2, 2.5f)]  // aux is flat
    [TestCase(false, Intensity.Full,  false, RotationMode.Sweep, 1, 0.5f)]
    [TestCase(false, Intensity.Full,  true,  RotationMode.Sweep, 0, 2.0f)]
    [TestCase(true,  Intensity.Low,   true,  RotationMode.Sweep, 2, 3.5f)]
    public void Burn_rate_follows_the_load(bool lamp, Intensity intensity, bool rotation, RotationMode mode,
      int auxiliaries, float expectedLitresPerHour)
    {
      var sim = Running(NewSimulation());
      sim.SetSwitch(Circuit.Lamp, lamp);
      sim.SetSwitch(Circuit.Rotation, rotation);
      if (auxiliaries > 0) sim.SetSwitch(Circuit.Radio, true);
      if (auxiliaries > 1) sim.SetSwitch(Circuit.Lift, true);
      sim.Intensity = intensity;
      sim.RotationMode = mode;

      Assert.That(sim.BurnRate, Is.EqualTo(expectedLitresPerHour).Within(0.001f));
    }
  
    [Test]
    public void A_third_auxiliary_breaker_will_not_latch()
    {
      var sim = Running(NewSimulation());

      Assert.That(sim.SetSwitch(Circuit.Radio, true), Is.True);
      Assert.That(sim.SetSwitch(Circuit.Lift, true), Is.True);
      Assert.That(sim.SetSwitch(Circuit.TowerLights, true), Is.False);
      Assert.That(sim.IsPowered(Circuit.TowerLights), Is.False);

      sim.SetSwitch(Circuit.Lift, false);
      Assert.That(sim.SetSwitch(Circuit.TowerLights, true), Is.True, "frees a slot once another is off");
    }

    [Test]
    public void Main_breaker_off_cuts_every_circuit_and_leaves_the_generator_idling()
    {
      var sim = Running(NewSimulation());
      sim.SetSwitch(Circuit.Lamp, true);
      sim.SetSwitch(Circuit.Radio, true);

      sim.SetMainBreaker(false);

      Assert.That(sim.IsPowered(Circuit.Lamp), Is.False);
      Assert.That(sim.IsPowered(Circuit.Radio), Is.False);
      Assert.That(sim.IsSwitchOn(Circuit.Lamp), Is.True, "the board keeps its switch positions");
      Assert.That(sim.GeneratorState, Is.EqualTo(GeneratorState.Running));
      Assert.That(sim.BurnRate, Is.EqualTo(0.5f).Within(0.001f));
    }

    [Test]
    public void Lightning_on_the_generator_building_trips_the_main_breaker()
    {
      var sim = Running(NewSimulation());
      sim.SetSwitch(Circuit.Lamp, true);

      sim.StrikeGeneratorBuilding();

      Assert.That(sim.MainBreakerOn, Is.False);
      Assert.That(sim.IsPowered(Circuit.Lamp), Is.False);

      sim.SetMainBreaker(true);
      Assert.That(sim.IsPowered(Circuit.Lamp), Is.True);
    }

    [Test]
    public void Lightning_on_the_lighthouse_burns_out_the_rotation_motor_until_repaired()
    {
      var sim = Running(NewSimulation());
      sim.SetSwitch(Circuit.Lamp, true);
      sim.SetSwitch(Circuit.Rotation, true);

      sim.StrikeLighthouse();

      Assert.That(sim.RotationMotorBurnt, Is.True);
      Assert.That(sim.IsRotationMotorTurning, Is.False);
      Assert.That(sim.IsPowered(Circuit.Lamp), Is.True, "only the motor is damaged");
      Assert.That(sim.BurnRate, Is.EqualTo(2f).Within(0.001f), "a dead motor draws nothing");

      sim.RepairRotationMotor();
      Assert.That(sim.IsRotationMotorTurning, Is.True);
    }
  
    [Test]
    public void Unattended_needles_drift_into_reduced_output_and_then_shut_the_generator_down()
    {
      var sim = Running(NewSimulation());
      CentreValves(sim);

      float degradedAt = -1f, shutdownAt = -1f;
      for (float hour = 0f; hour < 24f && shutdownAt < 0f; hour += 0.1f)
      {
        PassHours(sim, 0.1f);
        if (degradedAt < 0f && sim.OutputFactor < 1f) degradedAt = hour;
        if (sim.GeneratorState == GeneratorState.Off) shutdownAt = hour;
      }

      Assert.That(degradedAt, Is.GreaterThanOrEqualTo(3f), "a centred generator lasts an expedition");
      Assert.That(shutdownAt, Is.GreaterThan(degradedAt), "reduced output warns before the shutdown");
    }

    [Test]
    public void Reduced_output_runs_at_sixty_percent()
    {
      var sim = Running(NewSimulation());
      CentreValves(sim);

      sim.TurnValve(0, 0.3f); // needle to 0.9: amber

      Assert.That(sim.OutputFactor, Is.EqualTo(0.6f).Within(0.001f));
      Assert.That(sim.GeneratorState, Is.EqualTo(GeneratorState.Running));
    }

    [Test]
    public void Tending_the_valves_keeps_the_generator_at_full_output_all_night()
    {
      var sim = Running(NewSimulation());

      for (int hour = 0; hour < 18; hour++)
      {
        if (hour % 3 == 0) CentreValves(sim);
        PassHours(sim, 1f);
        Assert.That(sim.OutputFactor, Is.EqualTo(1f), $"hour {hour}");
      }
    }
  
    static PowerSimulation LampOn(PowerSimulation sim)
    {
      sim.SetSwitch(Circuit.Lamp, true);
      sim.SetSwitch(Circuit.Rotation, true);
      return sim;
    }

    [TestCase(Intensity.Full, 800f)]
    [TestCase(Intensity.Low, 300f)]
    public void A_powered_lamp_shines_at_the_set_intensity(Intensity intensity, float range)
    {
      var sim = LampOn(Running(NewSimulation()));
      CentreValves(sim);
      sim.Intensity = intensity;

      BeamState beam = sim.Beam;

      Assert.That(beam.IsLit, Is.True);
      Assert.That(beam.Intensity, Is.EqualTo(intensity));
      Assert.That(beam.RangeMetres, Is.EqualTo(range).Within(0.01f));
    }

    [Test]
    public void The_beam_is_dark_without_lamp_power_or_at_dark_intensity()
    {
      var sim = LampOn(Running(NewSimulation()));

      sim.Intensity = Intensity.Dark;
      Assert.That(sim.Beam.IsLit, Is.False);

      sim.Intensity = Intensity.Full;
      sim.SetSwitch(Circuit.Lamp, false);
      Assert.That(sim.Beam.IsLit, Is.False);
      Assert.That(sim.Beam.Intensity, Is.EqualTo(Intensity.Dark));
      Assert.That(sim.Beam.RangeMetres, Is.Zero);

      sim.SetSwitch(Circuit.Lamp, true);
      sim.StopGenerator();
      Assert.That(sim.Beam.IsLit, Is.False);
    }

    [Test]
    public void Reduced_output_shortens_the_beam()
    {
      var sim = LampOn(Running(NewSimulation()));
      CentreValves(sim);
      sim.TurnValve(0, 0.3f);

      Assert.That(sim.Beam.RangeMetres, Is.EqualTo(480f).Within(0.01f));
    }

    [Test]
    public void The_beam_rotates_only_on_sweep_with_a_working_powered_motor()
    {
      var sim = LampOn(Running(NewSimulation()));
      Assert.That(sim.Beam.IsRotating, Is.True);

      sim.RotationMode = RotationMode.Hold;
      sim.HeldSector = Sector.N;
      Assert.That(sim.Beam.IsRotating, Is.False);
      Assert.That(sim.Beam.RotationMode, Is.EqualTo(RotationMode.Hold));
      Assert.That(sim.Beam.HeldSector, Is.EqualTo(Sector.N));

      sim.RotationMode = RotationMode.Sweep;
      sim.SetSwitch(Circuit.Rotation, false);
      Assert.That(sim.Beam.IsRotating, Is.False);
    }

    [Test]
    public void Shutters_close_sectors_without_power()
    {
      var sim = NewSimulation(); // generator off: shutters are mechanical

      Assert.That(sim.Beam.IsSectorOpen(Sector.E), Is.True, "all open by default");

      sim.SetShutter(Sector.E, open: false);
      sim.SetShutter(Sector.SE, open: false);

      Assert.That(sim.Beam.IsSectorOpen(Sector.E), Is.False);
      Assert.That(sim.Beam.IsSectorOpen(Sector.SE), Is.False);
      Assert.That(sim.Beam.IsSectorOpen(Sector.W), Is.True);
      Assert.That(sim.Beam.OpenSectors, Is.EqualTo(0b1111_0011));
    }
  
    [Test]
    public void Refuelling_fills_the_day_tank_up_to_forty_litres()
    {
      var sim = NewSimulation(fuelLitres: 25f);

      Assert.That(sim.AddFuel(10f), Is.EqualTo(10f).Within(0.001f));
      Assert.That(sim.AddFuel(10f), Is.EqualTo(5f).Within(0.001f), "only what fits goes in");
      Assert.That(sim.FuelLitres, Is.EqualTo(40f).Within(0.001f));
      Assert.That(sim.FuelFraction, Is.EqualTo(1f).Within(0.001f));
    }

    [Test]
    public void The_generator_reports_why_it_started_or_stopped()
    {
      var sim = NewSimulation(fuelLitres: 0.2f);
      var events = new List<GeneratorEvent>();
      sim.GeneratorEventRaised += events.Add;

      sim.BeginIgnition();
      sim.ReleaseIgnition();                 // too early
      Running(sim);
      PassHours(sim, 1f);                    // runs dry

      Assert.That(events, Is.EqualTo(new[]
      {
        GeneratorEvent.IgnitionStarted, GeneratorEvent.IgnitionFailed,
        GeneratorEvent.IgnitionStarted, GeneratorEvent.Started,
        GeneratorEvent.RanDry,
      }));
    }

    [Test]
    public void The_generator_reports_a_vent_a_drift_shutdown_and_a_manual_stop()
    {
      var sim = NewSimulation();
      var events = new List<GeneratorEvent>();
      sim.GeneratorEventRaised += events.Add;

      sim.BeginIgnition();
      Hold(sim, 5f);                         // vents
      Running(sim);
      sim.TurnValve(0, 1f);                  // needle off the top
      Running(sim);
      sim.StopGenerator();

      Assert.That(events, Is.EqualTo(new[]
      {
        GeneratorEvent.IgnitionStarted, GeneratorEvent.IgnitionFailed,
        GeneratorEvent.IgnitionStarted, GeneratorEvent.Started, GeneratorEvent.ShutDown,
        GeneratorEvent.IgnitionStarted, GeneratorEvent.Started, GeneratorEvent.Stopped,
      }));
    }
  
    [TestCase(2.9f)]  // just after the last chamber is lit
    [TestCase(4.4f)]  // just before the first chamber vents
    public void A_clean_start_anywhere_in_the_window_settles_at_full_output(float releaseAfter)
    {
      var sim = NewSimulation();

      sim.BeginIgnition();
      Hold(sim, releaseAfter);
      sim.ReleaseIgnition();

      Assert.That(sim.GeneratorState, Is.EqualTo(GeneratorState.Running));
      Assert.That(sim.OutputFactor, Is.EqualTo(1f));
      for (int i = 0; i < PowerSimulation.ChamberCount; i++)
        Assert.That(sim.GetChamberGauge(i), Is.EqualTo(0.6f).Within(0.001f), $"chamber {i}");
    }

    [Test]
    public void Trimming_a_valve_brings_its_needle_back_to_the_middle_and_no_further()
    {
      var sim = Running(NewSimulation());
      sim.TurnValve(0, 0.3f); // amber, high

      sim.TrimValve(0, 0.2f);
      Assert.That(sim.GetChamberGauge(0), Is.EqualTo(0.7f).Within(0.001f));

      sim.TrimValve(0, 0.2f);
      Assert.That(sim.GetChamberGauge(0), Is.EqualTo(0.6f).Within(0.001f));
      Assert.That(sim.OutputFactor, Is.EqualTo(1f));
    }

    [Test]
    public void The_day_tank_never_starts_overfull()
    {
      var sim = NewSimulation(fuelLitres: 55f);

      Assert.That(sim.FuelLitres, Is.EqualTo(40f));
    }

    [Test]
    public void In_hold_the_carriage_can_still_be_turned_to_the_held_sector_while_the_motor_has_power()
    {
      var sim = LampOn(Running(NewSimulation()));
      sim.RotationMode = RotationMode.Hold;

      Assert.That(sim.CanTurnCarriage, Is.True);

      sim.StrikeLighthouse();
      Assert.That(sim.CanTurnCarriage, Is.False, "a burnt motor cannot turn it");

      sim.RepairRotationMotor();
      sim.SetSwitch(Circuit.Rotation, false);
      Assert.That(sim.CanTurnCarriage, Is.False, "nor an unpowered one");
    }
  }
}
