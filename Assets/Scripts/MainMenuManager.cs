using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject instructionsPanel;
    [SerializeField] string gameSceneName = "Game";     
    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void ToggleInstructions()
    {
        if (instructionsPanel) 
            instructionsPanel.SetActive(!instructionsPanel.activeSelf);
    }

    
    public void ShowInstructions()
    {
        if (instructionsPanel)
            instructionsPanel.SetActive(true);
    }

   
    public void HideInstructions()
    {
        if (instructionsPanel)
            instructionsPanel.SetActive(false);
    }

    public void QuitGame()
    {
       
        Application.Quit();
    }
}
