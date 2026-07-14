using UnityEngine;

public class BonusBlock : Block
{
    /// <summary>
    /// Bonus block
    /// </summary>

    #region Fields

   

    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();

        // set points the block is worth to the Bonus Block value
        // from configutils property
        BlockPoints = ConfigurationUtils.BonusBlockPoints;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
