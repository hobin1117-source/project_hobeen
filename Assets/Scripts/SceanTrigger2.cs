using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceanTrigger2 : MonoBehaviour
{
    public string sceneToLoad = "The Stack";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {

            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
