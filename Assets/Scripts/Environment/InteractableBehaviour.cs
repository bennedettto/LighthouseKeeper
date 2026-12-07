using System;
using System.Collections;
using HighlightPlus;
using LighthouseKeeper.GameStates;
using LighthouseKeeper.Player;
using UnityEngine;

namespace LighthouseKeeper.Environment
{
  public abstract class InteractableBehaviour : MonoBehaviour
  {
    enum Mode
    {
      Active,
      Nearby,
      Far,
    }

    static readonly int PLAYER_LAYER = 8;
    static readonly WaitForSeconds waitForSecondsHighFrequencyScan = new WaitForSeconds(0.3f);
    static readonly WaitForSeconds waitForSecondsLowFrequencyScan = new WaitForSeconds(2.5f);


    Mode mode = Mode.Far;

    [SerializeField] public string gameState = "interactable.state";

    [SerializeField] public HighlightEffect highlightTarget;
    public abstract bool Interact(out int state);
    public virtual bool StartInteract(out int state) { state = 0; return false; }
    public virtual bool StopInteract(out int state) { state = 0; return false; }
    protected abstract void Initialize(int state);


    void Awake()
    {
      #if UNITY_EDITOR
      Debug.Assert(LayerMask.LayerToName(PLAYER_LAYER).ToLower() == "player");
      #endif
    }

    void Start()
    {
      Initialize(GameState.Get(gameState));
    }

    void OnEnable()
    {
      StartCoroutine(CheckForPlayerCoroutine());
    }

    void OnDisable()
    {
      StopAllCoroutines();
    }


    const float ACTIVE_DISTANCE = 2.5f;
    const float NEARBY_DISTANCE = 15f;
    IEnumerator CheckForPlayerCoroutine()
    {
      // wait for a moment to let the player spawn
      yield return waitForSecondsHighFrequencyScan;

      Transform myTransform = transform;
      Transform playerTransform = PlayerController.Instance.transform;

      for (;;)
      {
        float distance = Vector3.Distance(myTransform.position, playerTransform.position);

        switch (mode, distance)
        {
          case (Mode.Active, > ACTIVE_DISTANCE):
            InteractionSystem.Instance.Unregister(this);
            mode = Mode.Nearby;
            break;

          case (Mode.Nearby, < ACTIVE_DISTANCE):
            InteractionSystem.Instance.Register(this);
            mode = Mode.Active;
            break;

          case (Mode.Nearby, > NEARBY_DISTANCE):
            mode = Mode.Far;
            break;

          case (Mode.Far, < NEARBY_DISTANCE):
            mode = Mode.Nearby;
            break;
        }


        yield return mode switch
        {
          Mode.Active => null,
          Mode.Nearby => waitForSecondsLowFrequencyScan,
          Mode.Far    => waitForSecondsHighFrequencyScan,
          _           => throw new ArgumentOutOfRangeException(),
        };
      }
      // ReSharper disable once IteratorNeverReturns
    }
  }
}
