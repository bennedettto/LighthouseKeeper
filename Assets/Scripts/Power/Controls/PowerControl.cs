using LighthouseKeeper.Environment;
using UnityEngine;

namespace LighthouseKeeper.Power
{
  // Base for the physical controls of the power plant and the light. Controls act on the
  // simulation directly; the PowerPlant publishes the result to GameState, so Interact
  // never writes this component's own gameState key.
  public abstract class PowerControl : InteractableBehaviour
  {
    [Header("Handle (optional)")]
    [Tooltip("Rotated about handleAxis to show the control's position.")]
    [SerializeField] protected Transform handle;
    [SerializeField] Vector3 handleAxis = Vector3.right;
    [SerializeField] float handleSpeed = 8f;

    [Header("Sounds (optional)")]
    [SerializeField] protected AudioClip clickSound;
    [SerializeField] protected AudioClip refusedSound;

    float handleAngle;

    protected static PowerSimulation Sim => PowerPlant.Instance.Simulation;

    public override bool Interact(out int state)
    {
      state = 0;
      if (PowerPlant.Instance != null) OnInteract();
      return false;
    }

    public override bool StartInteract(out int state)
    {
      state = 0;
      if (PowerPlant.Instance != null) OnPress();
      return false;
    }

    public override bool StopInteract(out int state)
    {
      state = 0;
      if (PowerPlant.Instance != null) OnRelease();
      return false;
    }

    protected virtual void OnInteract() { }
    protected virtual void OnPress() { }
    protected virtual void OnRelease() { }

    // The handle's target angle, read every frame so it also follows changes made elsewhere
    // (the console and the lantern levers share settings; lightning trips breakers).
    protected virtual float HandleAngle => 0f;

    protected override void Initialize(int state) { }

    protected virtual void LateUpdate()
    {
      if (handle == null || PowerPlant.Instance == null) return;

      handleAngle = Mathf.LerpAngle(handleAngle, HandleAngle, 1f - Mathf.Exp(-handleSpeed * Time.deltaTime));
      handle.localRotation = Quaternion.AngleAxis(handleAngle, handleAxis);
    }

    protected void PlayAt(AudioClip clip)
    {
      if (clip != null) AudioSource.PlayClipAtPoint(clip, transform.position);
    }
  }
}
