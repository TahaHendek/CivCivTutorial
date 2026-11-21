using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image[] playerHealthImages;

    [Header("Sprites")]
    [SerializeField] private Sprite playerHealthySprite;
    [SerializeField] private Sprite playerUnhealtySprite;

    [Header("Settings")]
    [SerializeField] private float scaleDuration;

    private RectTransform[] playerHealthTransforms;

    private void Awake() {
        playerHealthTransforms = new RectTransform[playerHealthImages.Length];

        for(int i = 0; i < playerHealthImages.Length; i++)
        {
            playerHealthTransforms[i] = playerHealthImages[i].GetComponent<RectTransform>();
        }
    }

    //For Test
    private void Update() {
        if (Input.GetKeyDown(KeyCode.O))
        {
            AnimateDamage();
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            AnimateDamageForAll();
        }
        if (Input.GetKeyDown(KeyCode.I))
        {
            AnimateHeal();
        }
    }

    public void AnimateHeal()
    {
        for(int i = playerHealthImages.Length - 1; i >= 0; i--)
        {
            if (playerHealthImages[i].sprite == playerUnhealtySprite)
            {
                AnimateHealSprite(playerHealthImages[i], playerHealthTransforms[i]);
                break;
            }
        }
    }

    public void AnimateDamage()
    {
        for(int i= 0; i < playerHealthImages.Length; i++)
        {
            if (playerHealthImages[i].sprite == playerHealthySprite)
            {
                AnimateDamageSprite(playerHealthImages[i], playerHealthTransforms[i]);
                break;
            }
        }
    }

    public void AnimateDamageForAll()
    {
        for(int i= 0; i < playerHealthImages.Length; i++)
        {
            AnimateDamageSprite(playerHealthImages[i], playerHealthTransforms[i]);
        }
    }

    private void AnimateDamageSprite(Image activeImage, RectTransform activeImageTransform)
    {
        activeImageTransform.DOScale(0f, scaleDuration).SetEase(Ease.InBack).OnComplete(() =>
        {
            activeImage.sprite = playerUnhealtySprite;
            activeImageTransform.DOScale(1f, scaleDuration).SetEase(Ease.OutBack);
        });
    }

    private void AnimateHealSprite(Image activeImage, RectTransform activeImageTransform)
    {
        activeImageTransform.DOScale(0f, scaleDuration).SetEase(Ease.InBack).OnComplete(() =>
        {
           activeImage.sprite = playerHealthySprite;
           activeImageTransform.DOScale(1f, scaleDuration).SetEase(Ease.OutBack);
        });
    }
}
