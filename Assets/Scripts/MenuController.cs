using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public GameObject settingsPanel; // панель настроек

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void PlayEasy()
    {
        DifficultyHolder.chosenDifficulty = Difficulty.Easy;
        SceneManager.LoadScene("GameScene");
    }

    public void PlayMedium()
    {
        DifficultyHolder.chosenDifficulty = Difficulty.Medium;
        SceneManager.LoadScene("GameScene");
    }

    public void PlayHard()
    {
        DifficultyHolder.chosenDifficulty = Difficulty.Hard;
        SceneManager.LoadScene("GameScene");
    }
        
        public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }


    public void QuitGame()
    {
        Application.Quit();
    }
}
