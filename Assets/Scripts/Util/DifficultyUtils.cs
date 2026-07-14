using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public static class DifficultyUtils 
{
    #region Fields

    static Difficulty difficulty;

    #endregion

    public static void Initialize()
    {
        // registers difficultymenu as the listener to start gameplay
        EventManager.AddGameStartedListener(HandleGameStartedEvent);
     }

    /// <summary>
    /// listening for the easy difficulty gameplay
    /// </summary>

    static void HandleGameStartedEvent(Difficulty gameDifficulty)
        {
            difficulty = gameDifficulty;
            SceneManager.LoadScene("Gameplay");

        // load the gameplay music
        AudioManager.PlayMusic("Gameplay");
        }

    /// <summary>
    /// Connecting the difficulty paramters back to configutils
    /// for impulse force
    /// </summary>
    public static float BallImpulseForce
    {
        get
        {
            switch (difficulty)
            {
                case Difficulty.Easy:
                    return ConfigurationUtils.EasyBallImpulseForce;
                case Difficulty.Medium:
                    return ConfigurationUtils.MediumBallImpulseForce;
                case Difficulty.Hard:
                    return ConfigurationUtils.HardBallImpulseForce;
                default:
                    return 0;
            }

        }
    }
    /// <summary>
    /// Connecting the difficulty paramters back to configutils
    /// for minimum spawn time
    /// </summary>
    public static float MinSpawnTimes
    {
        get
        {
            switch (difficulty)
            {
                case Difficulty.Easy:
                    return ConfigurationUtils.EasyMinSpawnTimes;
                case Difficulty.Medium:
                    return ConfigurationUtils.MediumMinSpawnTimes;
                case Difficulty.Hard:
                    return ConfigurationUtils.HardMinSpawnTimes;
                default:
                    return 0;
            }
        }
    }
    /// <summary>
    /// Connecting the difficulty paramters back to configutils
    /// for max spawn delay
    /// </summary>
    public static float MaxSpawnTimes
    {
        get
        {
            switch (difficulty)
            {
                case Difficulty.Easy:
                    return ConfigurationUtils.EasyMaxSpawnTimes;
                case Difficulty.Medium:
                    return ConfigurationUtils.MediumMaxSpawnTimes;
                case Difficulty.Hard:
                    return ConfigurationUtils.HardMaxSpawnTimes;
                default:
                    return 0;
            }
        }
    }
    
}
