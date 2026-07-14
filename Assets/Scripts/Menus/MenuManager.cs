using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages navigation through the menu system
/// </summary>
public static class MenuManager
{
    /// <summary>
    /// Goes to the menu with the given name
    /// </summary>
    /// <param name="name">name of the menu to go to</param>

    public static void GoToMenu(MenuName menuName)
    {
        switch (menuName)
        {
            // go to Main menu 
            case MenuName.MainMenu:
            SceneManager.LoadScene("MainMenu");
            break;
                           
            // go to difficulty screen to play
            case MenuName.DifficultyMenu:
                SceneManager.LoadScene("DifficultyMenu");
            break;

            // go to score
            case MenuName.Score:
                SceneManager.LoadScene("Score");
            break;

            // go to help from menu
            case MenuName.Help:
                SceneManager.LoadScene("Help");
            break;

            // enter initials after loss
            case MenuName.EnterInitials:
                SceneManager.LoadScene("EnterInitials");
            break;

            // pause the game ** through resources object (not new
            // scene
            case MenuName.Pause:
                Object.Instantiate(Resources.Load("PauseMenu"));
            break;

            // game over screen
            case MenuName.GameOver:
                Object.Instantiate(Resources.Load("GameOver"));
            break;

            // Quit confirmation screen
            case MenuName.QuitConfirmation:
                SceneManager.LoadScene("QuitConfirmation");
            break;

            // bug catch just in case
            default:
                Debug.LogWarning("Unhandled menu: " + menuName);
            break;
        }
    }
                

}
