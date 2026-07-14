using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class HUD : MonoBehaviour
{
    #region Fields

    [SerializeField] private GameObject ballsLeftObject;
    [SerializeField] private GameObject scoreObject;


    static int ballsLeft;
    static TMP_Text ballsLeftText;
    static int score;
    static TMP_Text scoreText;

    LastBallLostEvent lastBallLostEvent = new LastBallLostEvent();

    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // populate the balls left value and text field
        ballsLeft = ConfigurationUtils.BallsLeft;
        ballsLeftText = ballsLeftObject.GetComponent<TMP_Text>();

        // display text to show the correct number of balls left
        ballsLeftText.text = "Balls Left: "+ ballsLeft.ToString();

        // populate the score and text field
        score = 0;
        scoreText = scoreObject.GetComponent<TMP_Text>();

        // display text to show correct score
        scoreText.text = "Score: " + score.ToString();

        // adding listener for ball lost event
        EventManager.AddBallLostListener(BallLost);

        // adding listener for adding points (AddScore)
        EventManager.AddPointsAddedListener(AddScore);

        // adding invoker for last ball lost
        EventManager.AddLastBallLostInvoker(this);
    }

    private void BallLost()
    {
        // tell the HUD ball was lost and update text
        ballsLeft--;
        if (ballsLeft == 0)
        {
            lastBallLostEvent.Invoke();
        }
        ballsLeftText.text = "Balls Left: " + ballsLeft.ToString();
    }

    private void AddScore(int points)
    {
        // a block can add points to score
        score += points;
        
        scoreText.text = "Score: " + score.ToString();
        Debug.Log("AddScore called with: " + points);
    }

    public static int Score
    {
        get { return score; }
    }

    /// <summary>
    /// Adding the listener for the last ball lost event
    /// </summary>
    /// <param name="listener"></param>
    public void AddLastBallLostListener(UnityAction listener)
    {
        lastBallLostEvent.AddListener(listener);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
