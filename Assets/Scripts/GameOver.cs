using TMPro;
using UnityEngine;

/// <summary>
/// Pauses the game. Listens for the OnClick
/// events for the game over buttons
/// </summary>
public class GameOver : MonoBehaviour
{
    #region Fields

    public TMP_Text scoreText;

    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        // pauses the game
        Time.timeScale = 0;

        // adding game over background sound
        AudioManager.PlayMusic("GameOver");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// setting the score
    /// </summary>

    public void SetScore(int score)
    {
        scoreText.text = score.ToString();
    }

    /// <summary>
    /// When clicking the play again button to difficulty choice
    /// </summary>
    public void HandlePlayAgainButtonOnClickEvent()
    {
        Time.timeScale = 1;
        Destroy(gameObject);
        MenuManager.GoToMenu(MenuName.DifficultyMenu);
    }

    /// <summary>
    /// when clicking the quit button go to mainmenu
    /// </summary>
    public void HandleQuitButtonOnClickEvent()
    {
        // unpauses game, destroy menu, and go to main menu
        Time.timeScale = 1;
        Destroy(gameObject);
        AudioManager.PlayMusic("Menu");
        MenuManager.GoToMenu(MenuName.MainMenu);
        
    }
}
