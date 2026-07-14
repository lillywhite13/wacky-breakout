using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Initializes the game
/// </summary>
public class GameInitializer : MonoBehaviour 
{
    /// <summary>
    /// Awake is called before Start
    /// </summary>
	void Awake()
    {
        // initialize screen utils
        ScreenUtils.Initialize();

        // call the configurationUtils 
        ConfigurationUtils.Initialize();

        // call the difficultyUtils
        DifficultyUtils.Initialize();

    }
}
