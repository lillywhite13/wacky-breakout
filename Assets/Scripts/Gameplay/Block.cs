using UnityEngine;
using UnityEngine.Events;

public class Block : MonoBehaviour
{
    /// <summary>
    /// Break the block
    /// </summary>

    #region Fields

    private int blockPoints;
    public PointsAddedEvent pointsaddedEvent = new PointsAddedEvent();
    public BlockDestroyedEvent blockDestroyedEvent = new BlockDestroyedEvent();

    #endregion

    #region Public Methods

    /// <summary>
    /// Adds listeners for the points added event
    /// </summary>
    /// <param name="handler"></param>
    public void AddPointsAddedListener(UnityAction<int> handler)
    {
        pointsaddedEvent.AddListener(handler);
    }

    /// <summary>
    /// add block destroyed listeners for the event
    /// </summary>
    public void AddBlockDestroyedListener(UnityAction handler)
    {
        blockDestroyedEvent.AddListener(handler);
    }

    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        EventManager.AddPointsAddedInvoker(this);

        // invoker for the block destroyed event
        EventManager.AddBlockDestroyedInvoker(this);
    }
    
    public virtual void OnCollisionEnter2D(Collision2D coll)
    {
        Debug.Log("Hit by tag: " + coll.gameObject.tag + " name: "
            + coll.gameObject.name);
        if (coll.gameObject.CompareTag("Ball"))
        {
            // HUD.AddScore(blockPoints);

            // Invoking the UnityEvent for points added event 
            pointsaddedEvent.Invoke(blockPoints);
            Debug.Log("Points invoking: " + blockPoints);
            //sound effect
            AudioManager.PlaySoundEffect("BlockBreakPop");

            // remove it as an invoker before destroying
            EventManager.RemovePointsAddedInvoker(this);

            // add the block destroyed event listener BEFORE destroying game
            // object for frame rate
            blockDestroyedEvent.Invoke();

            Destroy(gameObject);

        }
    }
    protected int BlockPoints
    {
        get { return blockPoints; }
        set { blockPoints = value; }
    }
    
    // Update is called once per frame
    void Update()
    {

    }
}
