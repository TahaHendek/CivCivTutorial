using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform timerRotateableTransform;
    [SerializeField] private TMP_Text timerText;

    [Header("Settings")]
    [SerializeField] private float rotateDuration;
    [SerializeField] private Ease rotationEase;

    private float elapsedTime;
    private bool isTimerRunning;
    private Tween rotationTween;

    private void Start() {
        PlayRotationAnimation();
        StartTimer();

        GameManager.Instance.OnGameStateChanged += GameManager_OnGameStateChanged;
    }

    private void GameManager_OnGameStateChanged(GameState gameState)
    {
        switch (gameState)
        {
            case GameState.Pause:
                PauseTimer();
                break;
            case GameState.Resume:
                ResumeTimer();
                break;
        }
    }

    private void PlayRotationAnimation()
    {
        rotationTween = timerRotateableTransform.DORotate(new Vector3(0f, 0f, -360f), rotateDuration, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Restart).SetEase(rotationEase);
    }

    private void StartTimer()
    {
        isTimerRunning = true;
        elapsedTime = 0f;
        InvokeRepeating(nameof(UpdateTimerUI), 0f, 1f);
    }

    private void PauseTimer()
    {
        isTimerRunning = false;
        CancelInvoke(nameof(UpdateTimerUI));
        rotationTween.Pause();
    }

    private void ResumeTimer()
    {
        if (!isTimerRunning)
        {
            isTimerRunning = true;
            InvokeRepeating(nameof(UpdateTimerUI), 0f, 1f);
            rotationTween.Play();
        }
    }

    private void UpdateTimerUI()
    {
        if (!isTimerRunning)
        {
            return;
        }

        elapsedTime += 1f;

        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);

        timerText.text = string.Format("{0:00}:{1:00}", minutes ,seconds);
    }
}
