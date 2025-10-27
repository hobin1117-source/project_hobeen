using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum UIState2
{
    Home,
    Game,
    GameOver,
}


public class UIManager : MonoBehaviour
{
    HomeUI homeUI;
    GameUI gameUI;
    GameoverUI gameOverUI;
    private UIState2 currentState;

    private void Awake()
    {
        homeUI = GetComponentInChildren<HomeUI>(true);
        homeUI.Init(this);
        gameUI = GetComponentInChildren<GameUI>(true);
        gameUI.Init(this);
        gameOverUI = GetComponentInChildren<GameoverUI>(true);
        gameOverUI.Init(this);

        ChangeState(UIState2.Home);
    }

    public void SetPlayGame()
    {
        ChangeState(UIState2.Game);
    }

    public void SetGameOver()
    {
        ChangeState(UIState2.GameOver);
    }

    public void ChangeWave(int waveIndex)
    {
        gameUI.UpdateWaveText(waveIndex);
    }

    public void ChangePlayerHP(float currentHP, float maxHP)
    {
        gameUI.UpdateHPSlider(currentHP / maxHP);
    }

    public void ChangeState(UIState2 state)
    {
        currentState = state;
        homeUI.SetActive(currentState);
        gameUI.SetActive(currentState);
        gameOverUI.SetActive(currentState);
    }
}
