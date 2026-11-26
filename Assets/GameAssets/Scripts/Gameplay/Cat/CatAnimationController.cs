using UnityEngine;

public class CatAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator catAnimator;

    private CatStateController catStateController;

    private void Awake() {
        catStateController = GetComponent<CatStateController>();
    }

    private void Update() {
        SetCatAnimation();
    }

    private void SetCatAnimation()
    {
        var currentCatState = catStateController.GetCurrentState();

        switch (currentCatState)
        {
            case CatState.Idle:
                catAnimator.SetBool(Consts.CatAnimations.IS_IDLING, true);
                catAnimator.SetBool(Consts.CatAnimations.IS_WALKING, false);
                catAnimator.SetBool(Consts.CatAnimations.IS_RUNNING, false);
                break;
            case CatState.Walking:
                catAnimator.SetBool(Consts.CatAnimations.IS_IDLING, false);
                catAnimator.SetBool(Consts.CatAnimations.IS_WALKING, true);
                catAnimator.SetBool(Consts.CatAnimations.IS_RUNNING, false);
                break;
            case CatState.Running:
                catAnimator.SetBool(Consts.CatAnimations.IS_RUNNING, true);
                break;
            case CatState.Attacking:
                catAnimator.SetBool(Consts.CatAnimations.IS_ATTACKING, true);
                break;
        }
    }
}
