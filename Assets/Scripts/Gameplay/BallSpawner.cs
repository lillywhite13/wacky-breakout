using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    #region Fields

    [SerializeField] GameObject ballPrefab;
    Timer spawnTimer;
    // check if something is already at spawn location
    bool retrySpawn = false;
    Vector2 spawnLocationMin;
    Vector2 spawnLocationMax;

    #endregion


    /// <summary>
    /// immediately spawns a new ball
    /// </summary>

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // spawn a ball when script loads
        // Instantiate(ballPrefab, new Vector3(0,ScreenUtils.ScreenBottom
        //     + ScreenUtils.ScreenTop / 3,0),  
        //    Quaternion.identity);

        SpawnBall();

        // call spawnTimer, randomize the seconds, and run 
        Debug.Log("Spawning at: " + new Vector3(0, ScreenUtils.ScreenBottom + ScreenUtils.ScreenTop / 3, 0));
        spawnTimer = GetComponent<Timer>();
        float spawnDuration = Random.Range(ConfigurationUtils.MinSpawnTimes,
            ConfigurationUtils.MaxSpawnTimes);
        spawnTimer.Duration = spawnDuration;
        spawnTimer.Run();

        ///<summary>
        /// saving lower left and upper right corners in 
        /// start method
        ///</summary>

        Debug.Log("ScreenBottom: " + ScreenUtils.ScreenBottom + " ScreenTop: " + ScreenUtils.ScreenTop);
        GameObject tempBall = Instantiate<GameObject>(ballPrefab);
        CircleCollider2D collider = tempBall.GetComponent<CircleCollider2D>();
        float ballColliderHalfWidth = collider.radius; //BOX collider.size.x / 2;
        float ballColliderHalfHeight = collider.radius; // BOX collider.size.y / 2;
        Destroy(tempBall);

        // manually inputing spawn 
        float spawnX = 0;
        float spawnY = ScreenUtils.ScreenBottom + ScreenUtils.ScreenTop
            / 3;

        spawnLocationMin = new Vector2(spawnX - ballColliderHalfWidth,
            spawnY - ballColliderHalfHeight);
        spawnLocationMax = new Vector2(spawnX + ballColliderHalfWidth,
            spawnY + ballColliderHalfHeight);

        // add SpawnBall to Event Manager as a listener
        EventManager.AddBallDiedListener(SpawnBall);

        spawnTimer.AddTimerFinishedListener(HandleSpawnTimerFinished);

        EventManager.AddBallLostListener(SpawnBall);
    }

    private void SpawnBall()
    {
        Debug.Log("SpawnBall called");
        // spawns a new ball 
        // Instantiate(ballPrefab, new Vector3(0, ScreenUtils.ScreenBottom
        //     + ScreenUtils.ScreenTop / 3, 0), Quaternion.identity);

        // make sure we don't spawn into a collision
        if (Physics2D.OverlapArea(spawnLocationMin,spawnLocationMax) 
            == null)
        {
            Instantiate(ballPrefab);
        }
        // else
        // {
        //    retrySpawn = true;
        // }
    }

    // Update is called once per frame
    void Update()
    {
        // spawn timer finishes, spawn and restart timer
        // if (spawnTimer.Finished)
        // {
        //    spawnTimer.Stop();
        //    SpawnBall();
        //    spawnTimer.Duration = Random.Range(ConfigurationUtils.MinSpawnTimes,
        //        ConfigurationUtils .MaxSpawnTimes);
        //    spawnTimer.Run();
            
       // }

        // checking for retry 
        // if (retrySpawn)
        // {
        //    SpawnBall();
        // }
        
    }
    
    public void HandleSpawnTimerFinished()
    {
        SpawnBall();
        spawnTimer.Duration = Random.Range(ConfigurationUtils.MinSpawnTimes,
            ConfigurationUtils.MaxSpawnTimes);
        spawnTimer.Run();
    }


}
