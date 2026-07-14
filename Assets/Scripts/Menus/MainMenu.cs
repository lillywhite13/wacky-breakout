using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    /// <summary>
    /// Handles quitting the game 
    /// </summary>

    public void ExitGame()
    {
        Application.Quit();
    }

    /// <summary>
    /// Navigate to the Help screen
    /// </summary>

    public void GoToHelp()
    {
        MenuManager.GoToMenu(MenuName.Help);
    }

    /// <summary>
    /// Navigate to Difficulty menu
    /// </summary>
    
    public void GoToDifficulty()
    {
        MenuManager.GoToMenu(MenuName.DifficultyMenu);
    }
}
