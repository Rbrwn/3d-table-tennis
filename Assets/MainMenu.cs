using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene(1); // loads your game scene
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game"); // only works in build
    }
}