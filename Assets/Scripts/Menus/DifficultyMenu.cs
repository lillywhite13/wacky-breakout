using UnityEngine;
using UnityEngine.Events;

public class DifficultyMenu : MonoBehaviour
{
    GameStartedEvent gameStartedEvent = new GameStartedEvent();

    public void AddGameStartedListener(UnityAction<Difficulty> listener)
    {
        gameStartedEvent.AddListener(listener);
    }

    /// <summary>
    /// once difficulty button is clicked, starts gameplay
    /// </summary>
    void Start()
    {
        // registers difficultymenu (this) as the invoker to start game
        EventManager.AddGameStartedInvoker(this);

    }

    /// <summary>
    /// invoking the easy difficulty gameplay
    /// </summary>
    /// <param name="easygame">easy game</param>
    public void StartEasyGame()
    {
        gameStartedEvent.Invoke(Difficulty.Easy);
    }

    /// <summary>
    /// invoking the medium difficulty gameplay
    /// </summary>
    /// <param name="mediumgame">medium game</param>

    public void StartMediumGame()
    {
        gameStartedEvent.Invoke(Difficulty.Medium);
    }

    /// <summary>
    /// invoking the hard difficulty gameplay
    /// </summary>
    /// <param name="hardgame">hard game</param>

    public void StartHardGame()
    {
        gameStartedEvent.Invoke(Difficulty.Hard);
    }

}
