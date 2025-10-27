using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
public enum UIState
{
    Home,
    Game,
    Score,
}
public class UIManager3 : MonoBehaviour
{
    static UIManager3 instance;
    public static UIManager3 Instance
    {
        get
        {
            return instance;
        }
    }

    UIState currentState = UIState.Home;

    HomeUI2 homeUI2 = null;

    GameUI2 gameUI2 = null;

    ScoreUI2 scoreUI2 = null;

    TheStack theStack = null;
    private void Awake()
    {
        instance = this;
        theStack = FindObjectOfType<TheStack>();

        homeUI2 = GetComponentInChildren<HomeUI2>(true);
        homeUI2?.Init(this);
        gameUI2 = GetComponentInChildren<GameUI2>(true);
        gameUI2?.Init(this);
        scoreUI2 = GetComponentInChildren<ScoreUI2>(true);
        scoreUI2?.Init(this);

        ChangeState(UIState.Home);
    }


    public void ChangeState(UIState state)
    {
        currentState = state;
        homeUI2?.SetActive(currentState);
        gameUI2?.SetActive(currentState);
        scoreUI2?.SetActive(currentState);
    }

    public void OnClickStart()
    {
        theStack.Restart();
        ChangeState(UIState.Game);
    }

    public void OnClickExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit(); // 어플리케이션 종료
#endif
    }
    public void UpdateScore()
    {
        gameUI2.SetUI(theStack.Score, theStack.Combo, theStack.MaxCombo);
    }
}

