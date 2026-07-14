using UnityEngine;

public class SpeedupEffectMonitor : MonoBehaviour
{
    #region Fields

    Timer speedupTimer;
    float speedupFactor;

    #endregion

    #region Methods

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // set up timer and register as listener
        speedupTimer = gameObject.AddComponent<Timer>();
        EventManager.AddSpeedupEffectActivatedListener
            (HandleSpeedupEffectActivated);

        // register speedup timer 
        speedupTimer.AddTimerFinishedListener(HandleSpeedupTimerFinished);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void HandleSpeedupEffectActivated(float duration, float speedupFactor)
    {
        this.speedupFactor = speedupFactor;

        if (!speedupTimer.Running)
        {
            speedupTimer.Duration = duration;
            speedupTimer.Run();
        }
        else
        {
            speedupTimer.AddTime(duration);
        }

    }

    /// <summary>
    /// Method for handling speedupTimer Finished
    /// </summary>
    public void HandleSpeedupTimerFinished()
    {
        speedupTimer.Stop();
    }

    #endregion

    #region Properties

    /// <summary>
    /// add time remaining property
    /// </summary>

    public float TimeRemaining
    {
        get { return speedupTimer.TimeRemaining; }
    }

    /// <summary>
    /// speedup Factor to check if it's running
    /// </summary>
    /// <param name="speedup Factor"></param>
    /// <param name="speedupFactor"></param>
    
    public float SpeedupFactor
    {
        get { return speedupFactor; }
    }

    /// <summary>
    /// check if the timer is running
    /// </summary>
    public bool SpeedupActive
    {
        get { return speedupTimer.Running; }
    }

    #endregion

   
}
