using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get; private set;}

    public event Action<GameState> OnGameStateChanged;

    [Header("References")]
    [SerializeField] private EggCounterUI eggCounterUI;
    
    [Header("Settings")]
    [SerializeField] private int maxEggCount = 5;

    private GameState currentGameState;

    private int currentEggCount;

    private void Awake() {
        Instance = this;
    }

    private void OnEnable()
    {
        ChangeGameState(GameState.Play);
    }

    public void ChangeGameState(GameState gameState)
    {
        OnGameStateChanged?.Invoke(gameState);
        currentGameState = gameState;
        Debug.Log("Game State: " + gameState);
    }

    public void OnEggCollected()
    {
        currentEggCount++;
        eggCounterUI.SetEggCounterText(currentEggCount, maxEggCount);

        if (currentEggCount == maxEggCount)
        {
            // Win
            Debug.Log("Game Win");
            eggCounterUI.SetEggCompleted();
            ChangeGameState(GameState.GameOver);
        }
        Debug.Log("Egg Count:" + currentEggCount);
    }

    public GameState GetCurrentGameState()
    {
        return currentGameState;
    }
}
