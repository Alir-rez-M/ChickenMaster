using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public class KitchenGameManager : MonoBehaviour
{
    public static KitchenGameManager Instance { get; private set; } 
    [SerializeField] private float gameStartsTimerMax;
    [SerializeField] private float increaseRate;
    public event EventHandler OnCountDown;
    public enum GameStates
    {
        WaitingForCountDown,
        CountDown,
        GameStarts,
        GameOver
    }
    public GameStates state;
    float waitingForCountDownTimer = 1f;
    private float gameStartsTime = 0f;
    float countDownTimer = 3f;
    bool isGameStarts;
    bool isCountDown;
    bool gamePause;

    private void Awake()
    {
        if (Instance != null)
        {
            Instance = null;
        }
        Instance = this;
    }

    private void Start()
    {
        gameStartsTime = gameStartsTimerMax;
        state = GameStates.WaitingForCountDown;
        GameInput.Instance.OnPause += Instance_OnPause;
    }

    private void Instance_OnPause(object sender, EventArgs e)
    {
        PauseTheGame();
    }

    private void Update()
    {
        switch (state)
        {
            case GameStates.WaitingForCountDown:
                waitingForCountDownTimer -= Time.deltaTime;
                OnCountDown?.Invoke(this, EventArgs.Empty);
                if (waitingForCountDownTimer <= 0f)
                {
                    state = GameStates.CountDown;
                }

            break;
                case GameStates.CountDown:
                countDownTimer -= Time.deltaTime;
                OnCountDown?.Invoke(this, EventArgs.Empty);
                if (countDownTimer <= 0f)
                {
                    
                    state = GameStates.GameStarts;
                }
                break;
            case GameStates.GameStarts:
                gameStartsTime -= Time.deltaTime;
                OnCountDown?.Invoke(this, EventArgs.Empty);
                if (gameStartsTime <= 0f)
                {
                    state = GameStates.GameOver;
                    
                }
                break;
            case GameStates.GameOver:
                OnCountDown?.Invoke(this, EventArgs.Empty);
                UnityEngine.Debug.Log("GAMEOVER!!!!!");
                break;


        }
        UnityEngine.Debug.Log(gameStartsTime / gameStartsTimerMax);
        


    }
    public bool IsGameStarts()
    {
        return isGameStarts = state == GameStates.GameStarts; 
    }
    public bool IsCountDown()
    {
        return isCountDown = state == GameStates.CountDown; 
    }
    public float GetCountDownTimer()
    {
        return countDownTimer;
    }
    public bool IsGameOver()
    {
        return state == GameStates.GameOver;
    }

    public float GetGameTimer()
    {
        return gameStartsTime / gameStartsTimerMax;
    }
    public void IncreaseTime()
    {
        gameStartsTime += increaseRate;
        if (gameStartsTime > gameStartsTimerMax)
        {
            gameStartsTime = gameStartsTimerMax;
        }
    }

    public void PauseTheGame()
    {
        gamePause = !gamePause;

        if (gamePause)
        {
            Time.timeScale = 0;
            GamePuaseUI.Instance.Show();
        }
        else
        {
            Time.timeScale = 1f;
            GamePuaseUI.Instance.Hide();
            OptionUI.Instance.Hide();
        }
    }

    
    
}
