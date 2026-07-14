using UnityEngine;
using UnityEngine.Events;

public class EffectBlock : Block
{
    #region Fields

    // freezer block sprite
    [SerializeField] private Sprite freezerBlock;

    // speedup block sprite
    [SerializeField] private Sprite speedupBlock;

    EffectName effectName;

    // freezer duration
    float freezereffectDuration;

    // freezer effect
    FreezerEffectActivatedEvent freezerEffectActivatedEvent = 
        new FreezerEffectActivatedEvent();

    // speedup duration
    float speedupEffectDuration;

    // speedup effect
    SpeedupEffectActivatedEvent speedupEffectActivatedEvent = 
        new SpeedupEffectActivatedEvent();

    // speedup factor
    float speedupFactor;


    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        // run block parent 
        base.Start();

        // set the points block is worth to the Effect block value
        BlockPoints = ConfigurationUtils.EffectBlock;
    }

    public EffectName Effect
    {
        set
        {
            // set the field
            effectName = value;
            if (value == EffectName.Freezer)
            {
                GetComponent<SpriteRenderer>().sprite =
                    freezerBlock;
                freezereffectDuration = 
                    ConfigurationUtils.FreezerEffectDuration;
                EventManager.AddFreezerEffectActivatedInvoker(this); 
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite =
                    speedupBlock;
                speedupEffectDuration = 
                    ConfigurationUtils.SpeedupEffectDuration;
                speedupFactor = ConfigurationUtils.SpeedupFactor;
                EventManager.AddSpeedupEffectActivatedInvokers(this);
                ;
            }
        }
        
    }
    public void AddFreezerEffectActivatedListener(UnityAction<float> listener)
    {
        freezerEffectActivatedEvent.AddListener(listener);
    }

    public override void OnCollisionEnter2D(Collision2D coll)
    {
        // check if it's a freezer block
        if (effectName == EffectName.Freezer)
        {
            freezerEffectActivatedEvent.Invoke(freezereffectDuration);
            EventManager.RemoveFreezerEffectActivatedInvoker(this);
        }
        // or else it's a speedupblock
        else if (effectName == EffectName.Speedup)
                {
            speedupEffectActivatedEvent.Invoke(speedupEffectDuration, speedupFactor);
            EventManager.RemoveSpeedupEffectActivatedInvoker(this);
            
                }
        base.OnCollisionEnter2D(coll);
    }

    public void AddSpeedupEffectActivatedListener(UnityAction<float, float> listener)
    {
        speedupEffectActivatedEvent.AddListener(listener);
    }

     public void RemoveSpeedupEffectActivatedListener(UnityAction<float, float> listener)
    {
        speedupEffectActivatedEvent.RemoveListener(listener);
    }
}
