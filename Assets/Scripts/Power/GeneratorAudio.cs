using UnityEngine;

namespace LighthouseKeeper.Power
{
  // The generator's voice. Players should learn to hear its state from outside:
  // the engine note drops below 50% fuel, misses beats below 25% and coughs below 10%.
  // Reduced output makes the note waver.
  public class GeneratorAudio : MonoBehaviour
  {
    [SerializeField] AudioClip startupClip;
    [SerializeField] AudioClip runningClip;
    [SerializeField] AudioClip shutdownClip;
    [Tooltip("Optional: played when the ignite button is pressed.")]
    [SerializeField] AudioClip crankClip;
    [Tooltip("Optional: played when an ignition fails.")]
    [SerializeField] AudioClip sputterClip;
    [Tooltip("Optional: played now and then below 10% fuel.")]
    [SerializeField] AudioClip coughClip;

    [SerializeField] AudioSource audioSource;

    [Header("Fuel telegraphs")]
    [SerializeField] float lowFuelPitch = 0.9f;
    [SerializeField] float missedBeatSeconds = 0.12f;
    [SerializeField] Vector2 missedBeatInterval = new Vector2(1f, 2.5f);
    [SerializeField] Vector2 coughInterval = new Vector2(3f, 6f);

    [Header("Reduced output")]
    [SerializeField] float waverDepth = 0.06f;
    [SerializeField] float waverSpeed = 1.5f;

    float baseVolume;
    float nextMissedBeat;
    float missedBeatUntil;
    float nextCough;
    PowerSimulation sim;

    void Awake()
    {
      baseVolume = audioSource.volume;
      audioSource.clip = runningClip;
      audioSource.loop = true;
      audioSource.Stop();
    }

    void Start()
    {
      if (PowerPlant.Instance == null) return;

      sim = PowerPlant.Instance.Simulation;
      sim.GeneratorEventRaised += OnGeneratorEvent;
      if (sim.GeneratorState == GeneratorState.Running) audioSource.Play();
    }

    void OnDestroy()
    {
      if (sim != null) sim.GeneratorEventRaised -= OnGeneratorEvent;
    }

    void OnGeneratorEvent(GeneratorEvent e)
    {
      switch (e)
      {
        case GeneratorEvent.IgnitionStarted:
          PlayOneShot(crankClip);
          break;

        case GeneratorEvent.IgnitionFailed:
          audioSource.Stop();
          PlayOneShot(sputterClip);
          break;

        case GeneratorEvent.Started:
          PlayOneShot(startupClip);
          audioSource.PlayDelayed(startupClip != null ? startupClip.length : 0f);
          break;

        case GeneratorEvent.Stopped:
        case GeneratorEvent.ShutDown:
        case GeneratorEvent.RanDry:
          audioSource.Stop();
          PlayOneShot(shutdownClip);
          break;
      }
    }

    void Update()
    {
      if (sim == null || sim.GeneratorState != GeneratorState.Running) return;

      float fuel = sim.FuelFraction;
      float now = Time.time;

      float pitch = fuel < 0.5f ? lowFuelPitch : 1f;
      if (sim.OutputFactor < 1f)
        pitch += waverDepth * (Mathf.PerlinNoise1D(waverSpeed * now) * 2f - 1f);
      audioSource.pitch = pitch;

      // Missing beats: short drop-outs in the engine note.
      if (fuel < 0.25f && now >= nextMissedBeat)
      {
        missedBeatUntil = now + missedBeatSeconds;
        nextMissedBeat = now + Random.Range(missedBeatInterval.x, missedBeatInterval.y) * (fuel < 0.1f ? 0.5f : 1f);
      }
      audioSource.volume = now < missedBeatUntil ? 0f : baseVolume;

      if (fuel < 0.1f && now >= nextCough)
      {
        nextCough = now + Random.Range(coughInterval.x, coughInterval.y);
        PlayOneShot(coughClip);
      }
    }

    void PlayOneShot(AudioClip clip)
    {
      if (clip != null) audioSource.PlayOneShot(clip);
    }
  }
}
