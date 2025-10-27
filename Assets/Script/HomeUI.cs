using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HomeUI2 : BaseUI2
{
    Button startButton;
    Button exitButton;
    protected override UIState GetUIState()
    {
        return UIState.Home;
    }

    public override void Init(UIManager3 uiManager3)
    {
        base.Init(uiManager3);

        startButton = transform.Find("StartButton").GetComponent<Button>();
        exitButton = transform.Find("ExitButton").GetComponent<Button>();

        startButton.onClick.AddListener(OnClickStartButton);
        exitButton.onClick.AddListener(OnClickExitButton);
    }
    void OnClickStartButton()
    {
        uiManager3.OnClickStart();
    }

    void OnClickExitButton()
    {
        uiManager3.OnClickExit();
    }
}
