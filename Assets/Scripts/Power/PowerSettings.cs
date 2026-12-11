using System;
using UnityEngine;

namespace LighthouseKeeper.Power
{
  // Tuning for the PowerSimulation. Fuel figures are a working theory: playtest them.
  [Serializable]
  public class PowerSettings
  {
    [Header("Ignition (real seconds)")]
    [Tooltip("Gauge units per second. Needles climb one after another at this rate.")]
    public float ignitionFillPerSecond = 0.22f;
    [Tooltip("When each chamber's needle starts to climb after the button is pressed.")]
    public float[] ignitionStartDelays = { 0f, 0.5f, 1.0f };

    [Header("Gauge bands (shared by ignition and upkeep)")]
    [Tooltip("A chamber is lit at this reading. Below it, the output is reduced.")]
    public float greenLow = 0.4f;
    [Tooltip("Above this reading, the output is reduced.")]
    public float greenHigh = 0.8f;
    [Tooltip("At or below this reading, a running generator shuts down.")]
    public float shutdownLow = 0.2f;
    [Tooltip("At this reading a chamber vents: the ignition fails, or a running generator shuts down.")]
    public float vent = 1.0f;

    [Header("Upkeep (gauge units per in-game hour)")]
    public float driftMin = 0.03f;
    public float driftMax = 0.06f;
    [Tooltip("Output factor while any needle is outside the green band.")]
    public float reducedOutput = 0.6f;

    [Header("Fuel (litres, litres per in-game hour)")]
    public float tankLitres = 40f;
    public float idleBurn = 0.5f;
    public float lampFullBurn = 2f;
    public float lampLowBurn = 1f;
    public float rotationBurn = 2f;
    [Tooltip("Flat rate while at least one auxiliary (radio, lift, cottage or tower lights) has power.")]
    public float auxiliaryBurn = 0.5f;

    [Header("Beam range in metres, before reduced output")]
    public float lowRangeMetres = 300f;
    public float fullRangeMetres = 800f;

    [Header("Breakers")]
    [Tooltip("How many auxiliaries can be switched on at once.")]
    public int maxAuxiliaries = 2;
  }
}
