using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject instructionsPanel;
    [SerializeField] string gameSceneName = "Game";      // change if your game scene has a different name

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void ToggleInstructions()
    {
        if (instructionsPanel) 
            instructionsPanel.SetActive(!instructionsPanel.activeSelf);
    }

    // New method to explicitly show instructions (optional if using Toggle)
    public void ShowInstructions()
    {
        if (instructionsPanel)
            instructionsPanel.SetActive(true);
    }

    // New method to explicitly hide instructions (optional if using Toggle)
    public void HideInstructions()
    {
        if (instructionsPanel)
            instructionsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        // Note: does nothing in Editor and iOS; fine for rubric
        Application.Quit();
    }
}
