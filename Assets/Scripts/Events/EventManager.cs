using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Manages connections between event listeners and event 
/// invokers
/// </summary>
public static class EventManager
{
    #region Fields

    // save lists of invokers and listeners
    // ball died
    static List <Ball> ballDiedInvokers = new List <Ball>();
    static List<UnityAction> ballDiedListeners = new List<UnityAction>();

    // ball lost
    static List<Ball> ballLostInvokers = new List<Ball>();
    static List<UnityAction> ballLostListeners = new List<UnityAction>();

    // points added
    static List<Block> addpointsAddedInvokers = new List <Block>();
    static List<UnityAction<int>> addpointsAddedListeners = new List <UnityAction<int>>();

    // freezer effect activated 
    static List<EffectBlock> addfreezerEffectActivatedInvokers = new List <EffectBlock>();
    static List<UnityAction<float>> addfreezerEffectActivatedListeners = new List<UnityAction<float>>();
    
    // speedup effect activated
    static List<EffectBlock> addspeedupEffectActivatedInvokers = new List <EffectBlock>();
    static List<UnityAction<float, float>> addspeedupEffectActivatedListeners = new List<UnityAction<float, float>>();

    // gamestarted event using difficulty choice
    static List<DifficultyMenu> addgameStartedInvokers = new List <DifficultyMenu>();
    static List<UnityAction<Difficulty>> addgameStartedListeners = new List <UnityAction<Difficulty>>();

    // last ball lost event using HUD
    static List<HUD> addlastBallLostInvokers = new List<HUD>();
    static List<UnityAction> addlastBallLostListeners = new List<UnityAction>();

    // last block destroyed event using gameplay manager
    static List<Block> addblockDestroyedInvokers = new List<Block>();
    static List<UnityAction> addblockDestroyedListeners = new List<UnityAction>();
    
    #endregion

    #region Invokers

    /// <summary>
    /// Adds invokers for invokers list
    /// </summary>
    /// <param name="invoker"></param>
    public static void AddBallDiedInvoker(Ball invoker)
    {
        // add invokers to the invokers list and loop the 
        // listener
        ballDiedInvokers.Add(invoker);
        foreach (UnityAction listener in ballDiedListeners)
        {
            invoker.AddBallDiedListener(listener);
        }
    }
    public static void RemoveBallDiedInvoker(Ball invoker)
    {
        // when ball is destroyed, remove it from invokers list
        ballDiedInvokers.Remove(invoker);
    }

    public static void AddBallLostInvoker(Ball invoker)
    {
        ballLostInvokers.Add(invoker);
        foreach (UnityAction listener in ballLostListeners)
        {
            invoker.AddBallLostListener(listener);
        }
    }

    public static void RemoveBallLostInvoker(Ball invoker)
    {
        // when ball is lost(off screen) remove it from invokers list
        ballLostInvokers.Remove(invoker);
    }

    public static void AddPointsAddedInvoker(Block invoker)
    {
        // adding points
        addpointsAddedInvokers.Add(invoker);
        foreach (UnityAction<int> listener in addpointsAddedListeners)
        {
            invoker.AddPointsAddedListener(listener);
        }
    }

    public static void RemovePointsAddedInvoker(Block invoker)
    {
        addpointsAddedInvokers.Remove(invoker);
    }

    public static void AddFreezerEffectActivatedInvoker(EffectBlock invoker)
    {
        addfreezerEffectActivatedInvokers.Add(invoker);
        foreach (UnityAction<float> listener in addfreezerEffectActivatedListeners)
        {
            invoker.AddFreezerEffectActivatedListener(listener);
        }
    }

    public static void AddSpeedupEffectActivatedInvokers(EffectBlock invoker)
    {
        addspeedupEffectActivatedInvokers.Add(invoker);
            foreach (UnityAction<float, float> listener in addspeedupEffectActivatedListeners)
        {
            invoker.AddSpeedupEffectActivatedListener(listener);
        }
    }

    public static void AddGameStartedInvoker(DifficultyMenu invoker)
    {
        addgameStartedInvokers.Add(invoker);
        foreach (UnityAction<Difficulty> listener in addgameStartedListeners)
        {
            invoker.AddGameStartedListener(listener);
        }
    }

    // invoker to add last ball lost event
    public static void AddLastBallLostInvoker(HUD invoker)
    {
        addlastBallLostInvokers.Add(invoker);
        foreach (UnityAction listener in addlastBallLostListeners)
        {
            invoker.AddLastBallLostListener(listener);
        }
        
    }

    // invoker to add the last block destroyed event invoker
    public static void AddBlockDestroyedInvoker(Block invoker)
    {
        addblockDestroyedInvokers.Add(invoker);
        foreach (UnityAction listener in addblockDestroyedListeners)
        {
            invoker.AddBlockDestroyedListener(listener);
        }

    }
    /// <summary>
    /// Remove invoker
    /// </summary>
    /// <param name="invoker"></param>
    public static void RemoveFreezerEffectActivatedInvoker(EffectBlock invoker)
    {
        addfreezerEffectActivatedInvokers.Remove(invoker);
    }

    public static void RemoveSpeedupEffectActivatedInvoker(EffectBlock invoker)
    {
        addspeedupEffectActivatedInvokers.Remove(invoker);
    }
   
    

    #endregion

    #region Listeners

    /// <summary>
    /// adds listeners for listeners list
    /// </summary>
    /// <param name="listener"></param>

    public static void AddBallDiedListener(UnityAction listener)
    {
        // add listener to the listeners list and loop
        ballDiedListeners.Add(listener);
        foreach (Ball invoker in ballDiedInvokers)
        {
            invoker.AddBallDiedListener(listener);
        }
    }

    public static void AddBallLostListener(UnityAction listener)
    {
        ballLostListeners.Add(listener);
        foreach (Ball invoker in ballLostInvokers)
        {
            invoker.AddBallLostListener(listener);
        }
    }

    public static void AddPointsAddedListener(UnityAction<int> listener)
    {
        addpointsAddedListeners.Add(listener);
        foreach (Block invoker in addpointsAddedInvokers)
        {
           invoker.AddPointsAddedListener(listener);
            Debug.Log("AddPointsAddedListener, invoker count: " +
                addpointsAddedInvokers.Count);
        }
    }

    public static void AddFreezerEffectActivatedListener(UnityAction<float> listener)
    {
        addfreezerEffectActivatedListeners.Add(listener);
        foreach (EffectBlock invoker in addfreezerEffectActivatedInvokers)
        {
            invoker.AddFreezerEffectActivatedListener(listener);
        }
    }

    public static void AddSpeedupEffectActivatedListener(UnityAction<float, float> listener)
    {
        addspeedupEffectActivatedListeners.Add(listener);
        foreach (EffectBlock invoker in addspeedupEffectActivatedInvokers)
        {
            invoker.AddSpeedupEffectActivatedListener(listener);
        }
    }

    public static void AddGameStartedListener(UnityAction<Difficulty> listener)
    {
        addgameStartedListeners.Add(listener);
        foreach (DifficultyMenu invoker in addgameStartedInvokers)
        {
            invoker.AddGameStartedListener(listener);
        }
    }

    // listener for last ball lost 
    public static void AddLastBallLostListener(UnityAction listener)
    {
        addlastBallLostListeners.Add(listener);
        foreach (HUD invoker in addlastBallLostInvokers)
        {
            invoker.AddLastBallLostListener(listener);
        }
    }

    // listener for last block destroyed event
    public static void AddBlockDestroyedListener(UnityAction listener)
    {
        addblockDestroyedListeners.Add(listener);
        foreach (Block invoker in addblockDestroyedInvokers)
        {
            invoker.AddBlockDestroyedListener(listener);
        }
    }

    /// <summary>
    /// Remove a listener
    /// </summary>
    /// <param name="listener"></param>
    public static void RemoveSpeedupEffectActivatedListener(UnityAction<float, float>listener)
    {
        addspeedupEffectActivatedListeners.Remove(listener);
    }

    

    #endregion


}
