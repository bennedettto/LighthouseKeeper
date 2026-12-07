using UnityEngine;
using UnityEngine.VFX;

namespace LighthouseKeeper.Player
{
    public class VisualEffectWhenTired : MonoBehaviour
    {
        [SerializeField] VisualEffect fx;

        [SerializeField, Range(0, 1)] float debugTiredAmount;

        #if UNITY_EDITOR
        float TiredAmount => debugTiredAmount > 0 ? debugTiredAmount : StaminaSystem.Instance.TiredAmount;
        #else
        float TiredAmount => StaminaSystem.Instance.TiredAmount;
        #endif

        void Awake()
        {
            fx.enabled = false;
            StaminaSystem.OnStateChange += OnStaminaStateChanged;
        }


        void OnDestroy()
        {
            StaminaSystem.OnStateChange -= OnStaminaStateChanged;
        }

        void Update()
        {
            fx.SetFloat("Intensity", TiredAmount);
        }


        void OnStaminaStateChanged(StaminaSystem.State oldState, StaminaSystem.State newState)
        {
            enabled = fx.enabled = newState is StaminaSystem.State.Tired or StaminaSystem.State.Exhausted;
        }
    }
}