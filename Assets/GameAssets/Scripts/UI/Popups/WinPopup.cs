using MaskTransitions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinPopup : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TimerUI timerUI;
    [SerializeField] private Button oneMoreButton;
    [SerializeField] private Button MainMenuButton;
    [SerializeField] private TMP_Text timerText;

    private void OnEnable()
    {
        timerText.text = timerUI.GetFinalTime();

        oneMoreButton.onClick.AddListener(OnOneMoreButtonClicked);
        MainMenuButton.onClick.AddListener(() =>
        {
            TransitionManager.Instance.LoadLevel(Consts.SceneNames.MENU_SCENE);
        });
    }

    private void OnOneMoreButtonClicked()
    {
        TransitionManager.Instance.LoadLevel(Consts.SceneNames.GAME_SCENE);
    }
}
