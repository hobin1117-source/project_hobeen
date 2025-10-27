using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseUI2 : MonoBehaviour
{
    protected UIManager3 uiManager3;

    public virtual void Init(UIManager3 uiManager3)
    {
        this.uiManager3 = uiManager3;
    }

    protected abstract UIState GetUIState();
    public void SetActive(UIState state)
    {
        gameObject.SetActive(GetUIState() == state);
    }
}
