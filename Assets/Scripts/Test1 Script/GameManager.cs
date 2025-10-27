using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager2 : MonoBehaviour
{
    static GameManager2 gameManager2;

    public static GameManager2 Instance
    {
        get { return gameManager2; }
    }

    private int currentScore = 0;
    UIManager2 uiManager2;

    public UIManager2 UIManager
    {
        get { return uiManager2; }
    }

    private void Awake()
    {
        gameManager2 = this;
        uiManager2 = FindObjectOfType<UIManager2>();
    }
    private void Start()
    {
        uiManager2.UpdateScore(0);
    }

    public void GameOver()
    {
        Debug.Log("Game Over");
        uiManager2.SetRestart();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void AddScore(int score)
    {
        currentScore += score;
        uiManager2.UpdateScore(currentScore);

        Debug.Log("Score: " + currentScore);
    }
}
