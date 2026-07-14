using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// From the Help screen, hitting the back button will take 
/// you back to main menu
/// </summary>
public class HelpMenu : MonoBehaviour
{
    public void GoBackToMainMenu()
    {
        MenuManager.GoToMenu(MenuName.MainMenu);
    }
    
}
