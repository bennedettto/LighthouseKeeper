using LighthouseKeeper.GameStates;
using UnityEngine;

namespace LighthouseKeeper.Power
{
  // Runs the PowerSimulation in the scene and publishes its state to GameState,
  // so DependsOnState, gauges and other systems (#2 beam, #7 Regard) can read it.
  [DefaultExecutionOrder(-400)]
  public class PowerPlant : MonoBehaviour
  {
    public static PowerPlant Instance { get; private set; }

    [SerializeField] PowerSettings settings = new PowerSettings();

    [Tooltip("Until the game clock exists: one in-game hour is two real minutes.")]
    [SerializeField] float realSecondsPerGameHour = 120f;

    [SerializeField] int seed = 1931;

    [Header("Initial state")]
    [SerializeField] float initialFuelLitres = 40f;
    [SerializeField] bool mainBreakerOn = true;
    [SerializeField] Circuit[] switchedOn = { Circuit.Lamp, Circuit.Rotation };

    public PowerSimulation Simulation { get; private set; }
    public PowerSettings Settings => settings;

    void Awake()
    {
      Instance = this;

      Simulation = new PowerSimulation(settings, seed, initialFuelLitres);
      Simulation.SetMainBreaker(mainBreakerOn);
      foreach (Circuit circuit in switchedOn) Simulation.SetSwitch(circuit, true);

      Publish();
    }

    void OnDestroy()
    {
      if (Instance == this) Instance = null;
    }

    // The simulation reads one start delay per chamber.
    void OnValidate()
    {
      if (settings.ignitionStartDelays == null || settings.ignitionStartDelays.Length != PowerSimulation.ChamberCount)
        System.Array.Resize(ref settings.ignitionStartDelays, PowerSimulation.ChamberCount);
    }

    void Update()
    {
      float realSeconds = Time.deltaTime;
      Simulation.Tick(realSeconds, realSeconds / realSecondsPerGameHour);
      Publish();
    }

    // GameState.Set ignores unchanged values, so publishing every frame only fires on change.
    void Publish()
    {
      PowerSimulation sim = Simulation;
      BeamState beam = sim.Beam;

      GameState.Set(PowerKeys.GeneratorState, (int)sim.GeneratorState);
      GameState.Set(PowerKeys.GeneratorIsRunning, sim.GeneratorState == GeneratorState.Running ? 1 : 0);
      GameState.Set(PowerKeys.GeneratorOutput, Mathf.RoundToInt(100f * sim.OutputFactor));
      GameState.Set(PowerKeys.FuelLevel, Mathf.CeilToInt(100f * sim.FuelFraction));

      GameState.Set(PowerKeys.MainBreaker, sim.MainBreakerOn ? 1 : 0);
      for (int i = 0; i < PowerSimulation.CircuitCount; i++)
      {
        var circuit = (Circuit)i;
        GameState.Set(PowerKeys.Breaker[i], sim.IsSwitchOn(circuit) ? 1 : 0);
        GameState.Set(PowerKeys.Powered[i], sim.IsPowered(circuit) ? 1 : 0);
      }
      GameState.Set(PowerKeys.RotationMotorBurnt, sim.RotationMotorBurnt ? 1 : 0);

      GameState.Set(PowerKeys.LightIntensity, (int)sim.Intensity);
      GameState.Set(PowerKeys.LightRotation, (int)sim.RotationMode);
      GameState.Set(PowerKeys.LightHeldSector, (int)sim.HeldSector);
      GameState.Set(PowerKeys.LightShutters, beam.OpenSectors);

      GameState.Set(PowerKeys.BeamIsLit, beam.IsLit ? 1 : 0);
      GameState.Set(PowerKeys.BeamIntensity, (int)beam.Intensity);
      GameState.Set(PowerKeys.BeamRange, Mathf.RoundToInt(beam.RangeMetres));
      GameState.Set(PowerKeys.BeamIsRotating, beam.IsRotating ? 1 : 0);
    }
  }

  // GameState keys the PowerPlant publishes. Documented in Assets/gamestates.md.
  public static class PowerKeys
  {
    // Declared first: static initialisers run in order, and the circuit keys below need it.
    public static readonly string[] CircuitNames = { "lamp", "rotation", "radio", "lift", "cottageLights", "towerLights" };

    public static readonly int GeneratorState = GameState.GetHash("generator.state");
    public static readonly int GeneratorIsRunning = GameState.GetHash("generator.isRunning");
    public static readonly int GeneratorOutput = GameState.GetHash("generator.output");
    public static readonly int FuelLevel = GameState.GetHash("fuel.level");

    public static readonly int MainBreaker = GameState.GetHash("power.mainBreaker");
    public static readonly int RotationMotorBurnt = GameState.GetHash("rotation.motorBurnt");

    // Indexed by Circuit.
    public static readonly int[] Breaker = CircuitKeys("breaker.");
    public static readonly int[] Powered = CircuitKeys("power.");

    public static readonly int LightIntensity = GameState.GetHash("light.intensity");
    public static readonly int LightRotation = GameState.GetHash("light.rotation");
    public static readonly int LightHeldSector = GameState.GetHash("light.heldSector");
    public static readonly int LightShutters = GameState.GetHash("light.shutters");

    public static readonly int BeamIsLit = GameState.GetHash("beam.isLit");
    public static readonly int BeamIntensity = GameState.GetHash("beam.intensity");
    public static readonly int BeamRange = GameState.GetHash("beam.range");
    public static readonly int BeamIsRotating = GameState.GetHash("beam.isRotating");

    // Written by LightningStrikeInvokable, so each scripted strike happens once.
    public static readonly int StruckLighthouse = GameState.GetHash("lightning.struckLighthouse");
    public static readonly int StruckGenerator = GameState.GetHash("lightning.struckGenerator");

    static int[] CircuitKeys(string prefix)
    {
      var keys = new int[CircuitNames.Length];
      for (int i = 0; i < keys.Length; i++) keys[i] = GameState.GetHash(prefix + CircuitNames[i]);
      return keys;
    }
  }
}
