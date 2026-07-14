using UnityEngine;

public class Paddle : MonoBehaviour
{
    /// <summary>
    /// Paddle
    /// </summary>

    #region Fields

    Rigidbody2D rb2d;
    BoxCollider2D bc2d;
    float halfColliderWidth;

    // paddle will handle bounce angle
    const float BounceAngleHalfRange = 25f;
    float radians = BounceAngleHalfRange * Mathf.Deg2Rad;

    // timer for the freezer time
    Timer freezeTimer;

    // bool field to track if paddle is frozen
    bool paddleFrozen = false;

    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Paddle Start - paddleFrozen: " + paddleFrozen);
        rb2d = GetComponent<Rigidbody2D>();
        bc2d = GetComponent<BoxCollider2D>();
        halfColliderWidth = GetComponent<BoxCollider2D>().size.x / 2;

        // calculate half the width of the box collider
        float halfWidth = GetComponent<BoxCollider2D>().size.x / 2;

        // Add a timer component to paddle
        freezeTimer = gameObject.AddComponent<Timer>();

        // Add the listener for the freeze event
        EventManager.AddFreezerEffectActivatedListener
            (HandleFreezeEffectActivated);

        // register TimerFinishedEvent as a listener 
        freezeTimer.AddTimerFinishedListener(HandleFreezeTimerFinished);

        Debug.Log("Paddle Start complete - paddleFrozen: " + paddleFrozen);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        if (!paddleFrozen)
        {
            // Get horizontal input (-1, 0, or 1)
            float horizontalInput = Input.GetAxis("Horizontal");

            // Calculate how far to move this frame
            Vector2 moveDirection = new Vector2(horizontalInput, 0);
            Vector2 newPosition = rb2d.position + moveDirection *
                ConfigurationUtils.PaddleMoveUnitsPerSecond * Time.deltaTime;

            // Clamp FIRST, then move
            newPosition.x = CalculateClampedX(newPosition.x);
            rb2d.MovePosition(newPosition);

            // Move the rigidbody to the new position
            rb2d.MovePosition(newPosition);
            
        }
    }

    private float CalculateClampedX(float x)
    {
        float halfWidth = bc2d.size.x * transform.localScale.x / 2;
        float minX = ScreenUtils.ScreenLeft + halfWidth;
        float maxX = ScreenUtils.ScreenRight - halfWidth;
        return Mathf.Clamp(x, minX, maxX);
    }


    /// <summary>
    /// Detects collision with a ball to aim the ball
    /// </summary>
    /// <param name="coll">collision info</param>
    void OnCollisionEnter2D(Collision2D coll)
    {    
            if (coll.gameObject.CompareTag("Ball") && IsTopCollision2D(coll))
            {
                // calculate new ball direction
                float ballOffsetFromPaddleCenter = transform.position.x -
                    coll.transform.position.x;
                float normalizedBallOffset = ballOffsetFromPaddleCenter /
                    halfColliderWidth;
                float angleOffset = normalizedBallOffset * BounceAngleHalfRange;
                float angle = Mathf.PI / 2 + angleOffset;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Debug.Log("Offset: " + ballOffsetFromPaddleCenter + " Normalized: " + normalizedBallOffset);

                // play audio clip and tell ball to set direction to new direction
                AudioManager.PlaySoundEffect("PaddleBall");
                Ball ballScript = coll.gameObject.GetComponent<Ball>();
                ballScript.SetDirection(direction);

                

            }
        ///<summary>
        /// fix the bug so the ball does hit the side of paddle correctly
        /// </summary> 

        bool IsTopCollision2D(Collision2D coll)
        {
            ContactPoint2D[] contacts = new ContactPoint2D[1];
            coll.GetContacts(contacts);
            return contacts[0].point.y > transform.position.y;
        }
    }
    public void HandleFreezeEffectActivated(float handler)
    {
        Debug.Log("HandleFreezeEffectActivated called");
        paddleFrozen = true;
        if (!freezeTimer.Running)
        {
            freezeTimer.Duration = handler;
            freezeTimer.Run();
        }
        else 
        {
            freezeTimer.Duration = handler;
            freezeTimer.AddTime(handler);
        }
    }

    /// <summary>
    /// When the timer finishes, paddle moves again
    /// </summary>
    public void HandleFreezeTimerFinished()
    {
        Debug.Log("HandleFreezeTimerFinished called");
        paddleFrozen = false;
        freezeTimer.Stop();
    }
}

