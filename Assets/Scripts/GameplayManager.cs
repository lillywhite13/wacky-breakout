using UnityEngine;

/// <summary>
/// gameplay manager
/// </summary>

public class GameplayManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // registers the listener for lastballlostevent
        EventManager.AddLastBallLostListener(HandleLastBallLostEvent);

        // registers the listener for the blockdestroyedevent
        EventManager.AddBlockDestroyedListener(HandleBlockDestroyedEvent);
    }


    static void HandleLastBallLostEvent()
    {
        // score is already static, so call it bypassing HUD and store it
        // get the score from the HUD
         int score = HUD.Score;

        // call the game over prefab in resources and store it 
        GameObject gameOverObject = Object.Instantiate(Resources.Load("GameOver"))
            as GameObject;
        
        // get the script component off of object
        GameOver gameOverScript = gameOverObject.GetComponent<GameOver>();

        // call the method of score to appear in the script
        gameOverScript.SetScore(score);

    }

    /// <summary>
    /// handles the block destroyed event
    /// </summary>
    static void HandleBlockDestroyedEvent()
    {
        // find all GameObject tagged "block" 
        // check if that array's length equals to 1 - if so, run the exact same
        // game over logic for last ball lost event
        GameObject[] blocks = GameObject.FindGameObjectsWithTag("Block");
        if (blocks.Length == 1)
        {
            // score
            int score = HUD.Score;

            // game over prefab
            GameObject gameOverObject = Object.Instantiate(Resources.Load("GameOver"))
                as GameObject;

            // get script
            GameOver gameOverScript = gameOverObject.GetComponent<GameOver>();

            // call the method of score to appear in script
            gameOverScript.SetScore(score);
        }

    }

    /// <summary>
    /// manages the escape button 
    /// </summary>
    // Update is called once per frame
    void Update()
    {
        // pause game on escape key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            MenuManager.GoToMenu(MenuName.Pause);
        }

    }
}
