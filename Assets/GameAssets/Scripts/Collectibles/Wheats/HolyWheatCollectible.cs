using UnityEngine;

public class HolyWheatCollectible : MonoBehaviour, ICollectible
{
    [SerializeField] private PlayerController playerController;

   [SerializeField] private float forceIncrease;
   [SerializeField] private float resetBoostDuration;

   public void Collect()
    {
        playerController.SetJumpForce(forceIncrease, resetBoostDuration);
        Destroy(this.gameObject);
    }
}
