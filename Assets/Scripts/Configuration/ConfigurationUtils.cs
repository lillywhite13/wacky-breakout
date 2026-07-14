using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Provides access to configuration data
/// </summary>
public static class ConfigurationUtils
{
    // holds the object
    static ConfigurationData configurationData;

    #region Properties

    /// <summary>
    /// Gets the paddle move units per second
    /// </summary>
    /// <value>paddle move units per second</value>
    public static float PaddleMoveUnitsPerSecond
    {
        get { return configurationData.PaddleMoveUnitsPerSecond; }
    }

    public static float BallLifetime
    {
        get { return configurationData.BallLifetime; }
    }

    // directing generic to difficulty utils correlating to 
    // what difficulty chosen
    public static float MinSpawnTimes
    {
        get { return DifficultyUtils.MinSpawnTimes; }
    }

    public static float EasyMinSpawnTimes
    {
        get { return configurationData.EasyMinSpawnTimes; }
    }

    public static float MediumMinSpawnTimes
    {
        get { return configurationData.MediumMinSpawnTimes; }
    }

    public static float HardMinSpawnTimes
    {
        get { return configurationData.HardMinSpawnTimes; }
    }

    // directing generic to difficulty utils correlating to 
    // what difficulty chosen
    public static float MaxSpawnTimes
    {
        get { return DifficultyUtils.MaxSpawnTimes; }
    }

    public static float EasyMaxSpawnTimes
    {
        get { return configurationData.EasyMaxSpawnTimes; }
    }

    public static float MediumMaxSpawnTimes
    {
        get { return configurationData.MediumMaxSpawnTimes; }
    }

    public static float HardMaxSpawnTimes
    {
        get { return configurationData.HardMaxSpawnTimes; }
    }

    public static int BallsLeft
    {
        get { return configurationData.BallsLeft; }
    }

    public static int StandardBlock
    {
        get { return configurationData.StandardBlock; }
    }

    public static int BonusBlockPoints
    {
        get { return configurationData.BonusBlockPoints; }
    }

    public static int EffectBlock
    {
        get { return configurationData.EffectBlock; }
    }

    public static int StandardBlockProbability
    {
        get { return configurationData.StandardBlockProbability; }
    }

    public static int BonusBlockProbability
    {
        get { return configurationData.BonusBlockProbability; }
    }

    public static int FreezerBlockProbability
    {
        get { return configurationData.FreezerBlockProbability; }
    }

    public static int SpeedupBlockProbability
    {
        get { return configurationData.SpeedupBlockProbability; }
    }

    public static int FreezerEffectDuration
    {
        get { return configurationData.FreezerEffectDuration; }
    }

    public static float SpeedupEffectDuration
    {
        get { return configurationData.SpeedupEffectDuration; }
    }

    public static float SpeedupFactor
    {
        get { return configurationData.SpeedupFactor; }
    }

    #endregion

    /// <summary>
    /// Initializes the configuration utils
    /// </summary>
    public static void Initialize()
    {
        // populate the new field
        configurationData = new ConfigurationData();
    }

    ///<summary>
    /// Adding Impulse Force for the ball
    /// </summary>
    
    // redirecting the generic lines to difficulty correlating
    // to what difficulty chosen
    public static float BallImpulseForce
    {
        get { return DifficultyUtils.BallImpulseForce; }
    }

    public static float EasyBallImpulseForce
    {
        get { return configurationData.EasyBallImpulseForce; }
    }

    public static float MediumBallImpulseForce
    {
        get { return configurationData.MediumBallImpulseForce; }
    }

    public static float HardBallImpulseForce
    {
        get { return configurationData.HardBallImpulseForce; }
    }
}


