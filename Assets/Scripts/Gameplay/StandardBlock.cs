using UnityEngine;

public class StandardBlock : Block
{

    [SerializeField] private Sprite Block1;
    [SerializeField] private Sprite Block2;
    [SerializeField] private Sprite Block3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();

        // set points using BlockPoints property and value from ConfigUtils
        BlockPoints = ConfigurationUtils.StandardBlock;
        Debug.Log("StandardBlock points: " + BlockPoints);

        // store and randomly select 1 of 3 sprites
        int randomIndex = Random.Range(0, 3);
        switch (randomIndex)
        {
            case 0: GetComponent<SpriteRenderer>().sprite = Block1; 
                    break;
            case 1: GetComponent<SpriteRenderer>().sprite = Block2;
                    break;
            case 2: GetComponent<SpriteRenderer>().sprite = Block3;
                    break;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
