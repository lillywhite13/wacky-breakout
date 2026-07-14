using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class Ball : MonoBehaviour
{

    /// <summary>
    /// Ball
    /// </summary>

    #region Fields

    float angle = 20f;
    Timer deathTimer;
    Timer waitTimer;
    Timer speedupTimer;
    float speedupFactor;

    // balldiedevent
    public BallDiedEvent balldiedEvent = new BallDiedEvent();

    // balllostevent
    public BallLostEvent balllostEvent = new BallLostEvent();

    #endregion

    #region Public Method

    /// <summary>
    /// Handles the direction / speed of the ball
    /// </summary>
    /// <param name="direction"></param>
    public void SetDirection(Vector2 direction)
    {
        float currentSpeed = GetComponent<Rigidbody2D>().linearVelocity
            .magnitude;
        if (currentSpeed == 0)
        {
            currentSpeed = ConfigurationUtils.BallImpulseForce;
        }
        GetComponent<Rigidbody2D>().linearVelocity = direction
            * currentSpeed;
    }

    /// <summary>
    /// Adds listeners to the event 
    /// </summary>
    /// <param name="handler">listener</param>
    public void AddBallDiedListener(UnityAction handler)
    {
        balldiedEvent.AddListener(handler);
    }

    public void AddBallLostListener(UnityAction handler)
    {
        balllostEvent.AddListener(handler);
    }

    /// <summary>
    /// Handles activating the speedup effect
    /// </summary>
    /// <param name="duration"></param>
    /// <param name="speedupFactor"></param>
    public void HandleSpeedupEffectActivated(float duration, float speedupFactor)
    {
        GetComponent<Rigidbody2D>().linearVelocity *= speedupFactor;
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
    /// Event Managers on Destroying the ball
    /// </summary>
    public void OnDestroy()
    {
        // adding THIS ball to remove ball died invoker when destroyed
        EventManager.RemoveBallDiedInvoker(this);

        // adding THis ball to remove ball lost invoker when destroyed
        EventManager.RemoveBallLostInvoker(this);

        // removing listener for speedup event
        EventManager.RemoveSpeedupEffectActivatedListener(HandleSpeedupEffectActivated);
    }
        #endregion

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
    {
        
        // Get ball moving with 20 degree angle (convert radians)
        // float radians = angle * Mathf.Deg2Rad;
        // Vector2 forceDirection = new Vector2(Mathf.Cos(radians), 
        //    Mathf.Sin(radians));
        // Vector2 force = forceDirection * ConfigurationUtils.BallImpulseForce;
        // GetComponent<Rigidbody2D>().AddForce(force, 
        //    ForceMode2D.Impulse);

        // move ball in straight up and down force
        // GetComponent<Rigidbody2D>().AddForce(new Vector2(
        //    0, ConfigurationUtils.BallImpulseForce), ForceMode2D.Impulse);


        // Getting timers now (deathTimer; waitTimer; speedupTimer)
        Timer[] timers = GetComponents<Timer>();
        waitTimer = timers[0];
        deathTimer = timers[1];
        
        Debug.Log("timers[0] set to death timer duration");
        Debug.Log("timers[1] set to wait timer duration");
        Debug.Log("timers[2] set to speedup timer duration");

        // call timer 
        deathTimer.Duration = ConfigurationUtils.BallLifetime;

        // call run to start
        deathTimer.Run();

        // set duration to 1 second
        waitTimer.Duration = 1;

        // run timer
        waitTimer.Run();

        // Add and call speedup timer from config
        speedupTimer = gameObject.AddComponent<Timer>();
        
        //death timer listener for when it's finished (on destruction
        // method called 
        deathTimer.AddTimerFinishedListener(OnDestruction);
        
        // wait timer listener for when it's finished 
        waitTimer.AddTimerFinishedListener(HandleWaitTimerFinished);
        
        // registers THIS ball as an invoker for ball died Event Manager
        EventManager.AddBallDiedInvoker(this);

        // registers THIS ball as an invoker for ball lost Event Manager
        EventManager.AddBallLostInvoker(this);

        // register THIS ball as a listener for speedup event Event Manager
        EventManager.AddSpeedupEffectActivatedListener(HandleSpeedupEffectActivated);

        // register speedupTimer as a listener
        speedupTimer.AddTimerFinishedListener(HandleSpeedTimerFinished);
    
    }
    private void OnBecameInvisible()
    {
        if (!deathTimer.Finished && transform.position.y < ScreenUtils.ScreenBottom)
        {
            //if (FindObjectsByType<Ball>(FindObjectsSortMode.None).Length == 1)

            // Camera.main.GetComponent<BallSpawner>().SpawnBall();
            // INVOKE
            //balldiedEvent.Invoke();

            // Let HUD listen for ball lost event
            balllostEvent.Invoke();

            // remove the speedup event listener before destroying
            EventManager.RemoveSpeedupEffectActivatedListener(HandleSpeedupEffectActivated);

            //Destroy(gameObject);
            Destroy(gameObject);

            // call the HUD method
            // HUD.BallLost();
        }
    }
    private void HandleWaitTimerFinished()
    {
        Debug.Log("HandleWaitTimerFinished called");
        // now adding force after the waitTimer 
        // either by Utils script, or force depending if active
        if (EffectUtils.SpeedupActive)
        {
            this.speedupFactor = EffectUtils.SpeedupFactor;
            speedupTimer.Duration = EffectUtils.TimeRemaining;
            speedupTimer.Run();
            GetComponent<Rigidbody2D>().AddForce(new Vector2(
                0, -ConfigurationUtils.BallImpulseForce *
                EffectUtils.SpeedupFactor), ForceMode2D.Impulse);
        }
        else
        {
            GetComponent<Rigidbody2D>().AddForce(new Vector2(
                0, -ConfigurationUtils.BallImpulseForce),
                ForceMode2D.Impulse);
        }
    }
    void OnDestruction()
    {
        Debug.Log("OnDestruction called");
        balldiedEvent.Invoke();

        Destroy(gameObject);
    }
    private void HandleSpeedTimerFinished()
    {
        if (speedupFactor != 0)
        {
            GetComponent<Rigidbody2D>().linearVelocity /= speedupFactor;
        }
            speedupTimer.Stop();
    }

}


