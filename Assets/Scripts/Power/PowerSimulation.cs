namespace LighthouseKeeper.Power
{
  public enum GeneratorState
  {
    Off,
    Igniting,
    Running,
  }

  public enum GeneratorEvent
  {
    IgnitionStarted,
    IgnitionFailed, // released too early, or a chamber vented
    Started,
    Stopped,        // off switch
    ShutDown,       // a needle drifted out of range
    RanDry,
  }

  public enum Intensity
  {
    Dark = 0,
    Low = 1,
    Full = 2,
  }

  public enum RotationMode
  {
    Sweep = 0,
    Hold = 1,
  }

  // Beam sectors, clockwise from north. The island lies west; NE to S face open sea.
  public enum Sector
  {
    N = 0,
    NE = 1,
    E = 2,
    SE = 3,
    S = 4,
    SW = 5,
    W = 6,
    NW = 7,
  }

  // The light as it actually shines: the console settings combined with the power.
  public readonly struct BeamState
  {
    public readonly bool IsLit;
    public readonly Intensity Intensity;
    public readonly float RangeMetres;
    public readonly bool IsRotating;
    public readonly RotationMode RotationMode;
    public readonly Sector HeldSector;
    public readonly int OpenSectors; // bit per Sector, set when its shutter is open

    public BeamState(bool isLit, Intensity intensity, float rangeMetres, bool isRotating,
      RotationMode rotationMode, Sector heldSector, int openSectors)
    {
      IsLit = isLit;
      Intensity = intensity;
      RangeMetres = rangeMetres;
      IsRotating = isRotating;
      RotationMode = rotationMode;
      HeldSector = heldSector;
      OpenSectors = openSectors;
    }

    public bool IsSectorOpen(Sector sector) => (OpenSectors & (1 << (int)sector)) != 0;
  }

  // Circuits on the lighthouse breaker board. Radio and later are auxiliaries.
  public enum Circuit
  {
    Lamp = 0,
    Rotation = 1,
    Radio = 2,
    Lift = 3,
    CottageLights = 4,
    TowerLights = 5,
  }

  // The lighthouse's power plant and light, as one simulation with no Unity dependencies.
  // Real seconds drive the ignition; in-game hours drive fuel and upkeep drift.
  public sealed class PowerSimulation
  {
    public const int ChamberCount = 3;
    public const int CircuitCount = 6;
    const int AllSectorsOpen = 0xFF;

    readonly PowerSettings settings;
    readonly System.Random random;
    readonly float[] gauges = new float[ChamberCount];
    readonly float[] drift = new float[ChamberCount];
    readonly bool[] switches = new bool[CircuitCount];
    float ignitionTime;
    int openSectors = AllSectorsOpen;

    public PowerSimulation(PowerSettings settings, int seed, float fuelLitres)
    {
      this.settings = settings;
      random = new System.Random(seed);
      FuelLitres = System.Math.Clamp(fuelLitres, 0f, settings.tankLitres);
    }

    public event System.Action<GeneratorEvent> GeneratorEventRaised;

    public void Tick(float realSeconds, float gameHours)
    {
      if (GeneratorState == GeneratorState.Igniting) TickIgnition(realSeconds);
      if (GeneratorState == GeneratorState.Running) TickRunning(gameHours);
    }

    // ---- Generator -------------------------------------------------------

    public GeneratorState GeneratorState { get; private set; }

    // One gauge per chamber, 0 to 1. Ignition fills it; while running it drifts and the valve trims it.
    public float GetChamberGauge(int chamber) => gauges[chamber];

    public bool IsChamberLit(int chamber) => gauges[chamber] >= settings.greenLow;

    public float OutputFactor
    {
      get
      {
        if (GeneratorState != GeneratorState.Running) return 0f;

        for (int i = 0; i < ChamberCount; i++)
          if (gauges[i] < settings.greenLow || gauges[i] > settings.greenHigh) return settings.reducedOutput;
        return 1f;
      }
    }

    public bool BeginIgnition()
    {
      if (GeneratorState != GeneratorState.Off) return false;
      if (FuelLitres <= 0f) return false;

      GeneratorState = GeneratorState.Igniting;
      ignitionTime = 0f;
      Raise(GeneratorEvent.IgnitionStarted);
      return true;
    }

    public void ReleaseIgnition()
    {
      if (GeneratorState != GeneratorState.Igniting) return;

      if (!AllChambersLit())
      {
        Stop(GeneratorEvent.IgnitionFailed);
        return;
      }

      // Ignition complete: the needles settle in the middle of the green band, so any release
      // inside the window gives the same stable start.
      GeneratorState = GeneratorState.Running;
      for (int i = 0; i < ChamberCount; i++)
      {
        gauges[i] = GreenCentre;
        PickDrift(i);
      }
      Raise(GeneratorEvent.Started);
    }

    public void StopGenerator() => Stop(GeneratorEvent.Stopped);

    // Turns a chamber's valve by up to maxStep towards the middle of the green band. On reaching
    // the middle, the needle starts creeping again in a fresh direction.
    public void TrimValve(int chamber, float maxStep)
    {
      if (GeneratorState != GeneratorState.Running) return;

      float offset = GreenCentre - gauges[chamber];
      if (System.Math.Abs(offset) <= maxStep)
      {
        gauges[chamber] = GreenCentre;
        PickDrift(chamber);
        return;
      }

      gauges[chamber] += System.Math.Sign(offset) * maxStep;
    }

    float GreenCentre => 0.5f * (settings.greenLow + settings.greenHigh);

    // Valves only act on a running generator: without pressure there is nothing to trim.
    public void TurnValve(int chamber, float delta)
    {
      if (GeneratorState != GeneratorState.Running) return;

      gauges[chamber] += delta;
      PickDrift(chamber);
      ShutDownIfOutOfRange();
    }

    void TickIgnition(float realSeconds)
    {
      ignitionTime += realSeconds;
      for (int i = 0; i < ChamberCount; i++)
      {
        float climbing = ignitionTime - settings.ignitionStartDelays[i];
        gauges[i] = climbing > 0f ? climbing * settings.ignitionFillPerSecond : 0f;
        if (gauges[i] >= settings.vent)
        {
          Stop(GeneratorEvent.IgnitionFailed);
          return;
        }
      }
    }

    void TickRunning(float gameHours)
    {
      FuelLitres -= BurnRate * gameHours;
      if (FuelLitres <= 0f)
      {
        FuelLitres = 0f;
        Stop(GeneratorEvent.RanDry);
        return;
      }

      for (int i = 0; i < ChamberCount; i++) gauges[i] += drift[i] * gameHours;
      ShutDownIfOutOfRange();
    }

    bool AllChambersLit()
    {
      for (int i = 0; i < ChamberCount; i++)
        if (!IsChamberLit(i)) return false;
      return true;
    }

    // Each needle creeps one way, at its own speed, until its valve is turned.
    void PickDrift(int chamber)
    {
      float speed = settings.driftMin + (float)random.NextDouble() * (settings.driftMax - settings.driftMin);
      drift[chamber] = random.Next(2) == 0 ? -speed : speed;
    }

    void ShutDownIfOutOfRange()
    {
      for (int i = 0; i < ChamberCount; i++)
      {
        if (gauges[i] > settings.shutdownLow && gauges[i] < settings.vent) continue;
        Stop(GeneratorEvent.ShutDown);
        return;
      }
    }

    void Stop(GeneratorEvent reason)
    {
      if (GeneratorState == GeneratorState.Off) return;

      GeneratorState = GeneratorState.Off;
      for (int i = 0; i < ChamberCount; i++) gauges[i] = 0f;
      Raise(reason);
    }

    void Raise(GeneratorEvent e) => GeneratorEventRaised?.Invoke(e);

    // ---- Fuel ------------------------------------------------------------

    public float FuelLitres { get; private set; }
    public float FuelFraction => FuelLitres / settings.tankLitres;

    // Returns the litres that went in; the rest does not fit.
    public float AddFuel(float litres)
    {
      float added = System.Math.Min(litres, settings.tankLitres - FuelLitres);
      if (added <= 0f) return 0f;

      FuelLitres += added;
      return added;
    }

    // Litres per in-game hour. The loads add up; with no load the generator idles.
    public float BurnRate
    {
      get
      {
        if (GeneratorState != GeneratorState.Running) return 0f;

        float load = 0f;
        if (IsPowered(Circuit.Lamp))
        {
          load += Intensity switch
          {
            Intensity.Full => settings.lampFullBurn,
            Intensity.Low  => settings.lampLowBurn,
            _              => 0f,
          };
        }

        if (IsRotationMotorTurning) load += settings.rotationBurn;
        if (AnyAuxiliaryPowered()) load += settings.auxiliaryBurn;

        return load > settings.idleBurn ? load : settings.idleBurn;
      }
    }

    // ---- Breakers --------------------------------------------------------

    // Generator-building breaker. Off: the generator idles and nothing has power.
    public bool MainBreakerOn { get; private set; } = true;
    public void SetMainBreaker(bool on) => MainBreakerOn = on;

    // Lighthouse board. Returns false when the switch will not latch (auxiliary limit).
    public bool SetSwitch(Circuit circuit, bool on)
    {
      if (on && IsAuxiliary(circuit) && !switches[(int)circuit] && AuxiliariesOn() >= settings.maxAuxiliaries)
        return false;

      switches[(int)circuit] = on;
      return true;
    }

    public bool IsSwitchOn(Circuit circuit) => switches[(int)circuit];

    public bool IsPowered(Circuit circuit) =>
      GeneratorState == GeneratorState.Running && MainBreakerOn && switches[(int)circuit];

    public bool RotationMotorBurnt { get; private set; }
    public void RepairRotationMotor() => RotationMotorBurnt = false;

    // The motor can turn the lens carriage: in Sweep it does so constantly; in Hold it only
    // brings the beam round to the held sector.
    public bool CanTurnCarriage => !RotationMotorBurnt && IsPowered(Circuit.Rotation);

    public bool IsRotationMotorTurning => RotationMode == RotationMode.Sweep && CanTurnCarriage;

    // Scripted strikes, fired by the weather director or a set piece.
    public void StrikeLighthouse() => RotationMotorBurnt = true;
    public void StrikeGeneratorBuilding() => MainBreakerOn = false;

    static bool IsAuxiliary(Circuit circuit) => circuit >= Circuit.Radio;

    int AuxiliariesOn()
    {
      int count = 0;
      for (var c = Circuit.Radio; c <= Circuit.TowerLights; c++)
        if (switches[(int)c]) count++;
      return count;
    }

    bool AnyAuxiliaryPowered()
    {
      for (var c = Circuit.Radio; c <= Circuit.TowerLights; c++)
        if (IsPowered(c)) return true;
      return false;
    }

    // ---- Light console (mechanical: no power needed) ----------------------

    public Intensity Intensity { get; set; } = Intensity.Full;
    public RotationMode RotationMode { get; set; }
    public Sector HeldSector { get; set; }

    public void SetShutter(Sector sector, bool open)
    {
      if (open) openSectors |= 1 << (int)sector;
      else openSectors &= ~(1 << (int)sector);
    }

    public BeamState Beam
    {
      get
      {
        bool isLit = IsPowered(Circuit.Lamp) && Intensity != Intensity.Dark;
        float range = !isLit ? 0f
          : (Intensity == Intensity.Full ? settings.fullRangeMetres : settings.lowRangeMetres) * OutputFactor;

        return new BeamState(isLit, isLit ? Intensity : Intensity.Dark, range, IsRotationMotorTurning,
          RotationMode, HeldSector, openSectors);
      }
    }
  }
}
