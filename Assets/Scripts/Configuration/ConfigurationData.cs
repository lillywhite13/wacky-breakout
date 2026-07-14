using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// A container for the configuration data
/// </summary>
public class ConfigurationData
{
    #region Fields

    const string ConfigurationDataFileName = "ConfigurationData.csv";

    // configuration data
    float paddleMoveUnitsPerSecond = 20;
    float ballImpulseForce = 5;
    float easyBallImpulseForce = 5;
    float mediumBallImpulseForce = 10;
    float hardBallImpulseForce = 15;
    float ballLifetime = 10;
    float minSpawnTimes = 7;
    float easyMinSpawnTimes = 7;
    float mediumMinSpawnTimes = 5;
    float hardMinSpawnTimes = 4;
    float maxSpawnTimes = 12;
    float easyMaxSpawnTimes = 12;
    float mediumMaxSpawnTimes = 9;
    float hardMaxSpawnTimes = 6;
    int ballsLeft = 5;
    int standardBlock = 1;
    int bonusblockPoints = 2;
    int effectBlock = 5;

    int standardBlockProbability = 70;
    int bonusBlockProbability = 20;
    int freezerBlockProbability = 5;
    int speedBlockProbability = 5;
    int freezereffectDuration = 2;
    float speedupEffectDuration = 3;
    float speedupFactor = 1.5f;

    // holds reference to audio 
    AudioSource menuMusic;

    #endregion

    #region Properties

    /// <summary>
    /// Gets the paddle move units per second
    /// </summary>
    /// <value>paddle move units per second</value>
    public float PaddleMoveUnitsPerSecond
    {
        get { return paddleMoveUnitsPerSecond; }
    }

    // *** leaving in for now
    public float BallImpulseForce
    {
        get { return  ballImpulseForce; }
    }

    /// <summary>
    /// Gets the impulse force to apply for easy level to move the ball
    /// </summary>
    /// <value>impulse force</value>
    public float EasyBallImpulseForce
    {
        get { return easyBallImpulseForce; }    
    }

    /// <summary>
    /// impulse force for medium ball 
    /// </summary>

    public float MediumBallImpulseForce
    {
        get { return mediumBallImpulseForce; }
    }

    /// <summary>
    /// impulse force for hard ball
    /// </summary>

    public float HardBallImpulseForce
    {
        get { return hardBallImpulseForce; }
    }

    /// <summary>
    /// Gets the number of seconds the ball lives
    /// </summary>
    /// <value>ball life seconds</value>
    public float BallLifetime
    {
        get { return ballLifetime; }
    }

    //*** leavings in for now
    public float MinSpawnTimes
    {
        get { return minSpawnTimes; }
    }

    /// <summary>
    /// Gets the minimum number of seconds for a ball spawn
    /// </summary>
    /// <value>minimum spawn seconds</value>
    public float EasyMinSpawnTimes
    {
        get { return easyMinSpawnTimes; }
    }

    /// <summary>
    /// Gets the min number of seconds for ball spawn in medium
    /// </summary>

    public float MediumMinSpawnTimes
    {
        get { return mediumMinSpawnTimes; }
    }

    /// <summary>
    /// gets the min number of seconds for ball spawn in hard
    /// </summary>

    public float HardMinSpawnTimes
    {
        get { return hardMinSpawnTimes; }
    }

    // *** leavings the ins for now
    public float MaxSpawnTimes
    {
        get { return maxSpawnTimes; }
    }

    /// <summary>
    /// Gets the maximum number of seconds for a ball spawn
    /// </summary>
    /// <value>maximum spawn seconds</value>
    public float EasyMaxSpawnTimes
    {
        get { return easyMaxSpawnTimes; }
    }

    /// <summary>
    /// Gets the max number of seconds for ball spawn in medium
    /// </summary>

    public float MediumMaxSpawnTimes
    {
        get { return mediumMaxSpawnTimes; }
    }

    /// <summary>
    /// Gets the max number of seconds for ball spawn in hard
    /// </summary>

    public float HardMaxSpawnTimes
    {
        get { return hardMaxSpawnTimes; }
    }

    /// <summary>
    /// gets the number of balls left 
    /// </summary>
    
    public int BallsLeft
    {
        get { return ballsLeft; }
    }

    public int StandardBlock
    {
        get { return standardBlock; }
    }

    /// <summary>
    /// gets the bonus block points
    /// </summary>

    public int BonusBlockPoints
    {
        get { return bonusblockPoints; }
    }

    /// <summary>
    /// adding the effect block points
    /// </summary>

    public int EffectBlock
    {
        get { return effectBlock; }
    }

    /// <summary>
    /// adding probability of hitting standardBlock
    /// </summary>

    public int StandardBlockProbability
    {
        get { return standardBlockProbability; }
    }

    /// <summary>
    /// adding probability of hitting bonusBlock
    /// </summary>

    public int BonusBlockProbability
    {
        get { return bonusBlockProbability; }
    }

    /// <summary>
    /// adding probability of hitting freezerBlock
    /// </summary>

    public int FreezerBlockProbability
    {
        get { return freezerBlockProbability; }
    }

    /// <summary>
    /// adding probability of hitting speedupBlock
    /// </summary>

    public int SpeedupBlockProbability
    {
        get { return speedBlockProbability;  }
    }

    public int FreezerEffectDuration
    {
        get { return freezereffectDuration; }
    }

    /// <summary>
    /// adding the speedup effect duration
    /// </summary>
    public float SpeedupEffectDuration
    {
        get { return speedupEffectDuration; }
    }

    /// <summary>
    /// adding the speedup effect factor
    /// </summary>
    public float SpeedupFactor
    {
        get { return speedupFactor; }
    }

    #endregion

    #region Constructor

    /// <summary>
    /// Constructor
    /// Reads configuration data from a file. If the file
    /// read fails, the object contains default values for
    /// the configuration data
    /// </summary>
    public ConfigurationData()
    {
        // read and save configuration data from file
        StreamReader input = null;
        try
        {
            input = File.OpenText(Path.Combine(
                Application.streamingAssetsPath,
                "ConfigurationDataBreakout.csv"));

                string names = input.ReadLine();
                string values = input.ReadLine();


            // set configuration data fields
            SetConfigurationDataFields(values);
        }
        catch (Exception e)
        {
            
        }
        finally
        {
            // always close input file
            if (input != null)
            {
                input.Close();
            }
        }
    }

    /// <summary>
    /// sets the configuration data fields from the provided
    /// csv string
    /// </summary>
    /// <param name="csvValues">csv string of values</param>
    
    void SetConfigurationDataFields(string csvValues)
    {
        string[] values = csvValues.Split(',');

        paddleMoveUnitsPerSecond = float.Parse(values[0]);
        ballImpulseForce = float.Parse(values[1]);
        easyBallImpulseForce = float.Parse(values[2]);
        mediumBallImpulseForce = float.Parse(values[3]);
        hardBallImpulseForce = float.Parse(values[4]);
        ballLifetime = float.Parse(values[5]);
        minSpawnTimes = float.Parse(values[6]);
        easyMinSpawnTimes = float.Parse(values[7]);
        mediumMinSpawnTimes = float.Parse(values[8]);
        hardMinSpawnTimes = float.Parse(values[9]);
        maxSpawnTimes = float.Parse(values[10]);
        easyMaxSpawnTimes = float.Parse(values[11]);
        mediumMaxSpawnTimes = float.Parse(values[12]);
        hardMaxSpawnTimes = float.Parse(values[13]);
        ballsLeft = int.Parse(values[14]);
        standardBlock = int.Parse(values[15]);
        bonusblockPoints = int.Parse(values[16]);
        effectBlock = int.Parse(values[17]);
        standardBlockProbability = int.Parse(values[18]);
        bonusBlockProbability = int.Parse(values[19]);
        freezerBlockProbability = int.Parse(values[20]);
        speedBlockProbability = int.Parse(values[21]);
        freezereffectDuration = int.Parse(values[22]);
        speedupEffectDuration = float.Parse(values[23]);
        speedupFactor = float.Parse(values[24]);
    }
   

    #endregion
}
