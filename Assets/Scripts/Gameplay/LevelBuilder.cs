using UnityEngine;

public class LevelBuilder : MonoBehaviour
{
    /// <summary>
    /// building the level
    /// </summary>

    #region Fields

    [SerializeField] GameObject paddlePrefab;
    [SerializeField] GameObject standardblockPrefab;
    [SerializeField] GameObject bonusblockPrefab;
    [SerializeField] GameObject effectblockPrefab;

    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // add where the paddle is being spawned , and spawn
        Vector3 paddlePos = Camera.main.ScreenToWorldPoint(new Vector3(
            Screen.width / 2, 0, 10));
        Instantiate(paddlePrefab, paddlePos, Quaternion.identity);

        // add where the temporary block spawns, and spawn
        GameObject tempBlock = Instantiate(standardblockPrefab, Vector3.zero,
            Quaternion.identity);

        // get the spriterenderer read tempblock width and height 
        SpriteRenderer tempRenderer = tempBlock.GetComponent
            <SpriteRenderer>();
        // (store in float)
        float blockWidth = tempRenderer.bounds.size.x;
        float blockHeight = tempRenderer.bounds.size.y;
        Destroy(tempBlock);

        // 1/5 of the top of the screen (store separately to make it easy
        float startX = ScreenUtils.ScreenLeft;
        float startY = ScreenUtils.ScreenTop - ScreenUtils.ScreenTop / 5;
        float screenWidth = ScreenUtils.ScreenRight - ScreenUtils.ScreenLeft;

        // how many columns of blocks
        int columns = (int)(screenWidth / blockWidth);
        Debug.Log($"screenWidth (LevelBuilder) = {screenWidth}, blockWidth = {blockWidth}, columns = {columns}");
        Debug.Log($"ScreenLeft = {ScreenUtils.ScreenLeft}, ScreenRight = {ScreenUtils.ScreenRight}, ScreenTop = {ScreenUtils.ScreenTop}");
        // outer loop for the 3 rows of blocks; inner loop columns
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                // GameObject block = Instantiate(effectblockPrefab, new Vector3(startX +
                //         (j * blockWidth), startY - (i * blockHeight), 0), Quaternion.identity);

                // save the instantiated block as a variable to get 
                // effectBlock component and set the effect property
                // block.GetComponent<EffectBlock>().Effect = EffectName.Speedup;
                PlaceBlock(new Vector3(startX + (j * blockWidth),
                    startY - (i * blockHeight), 0));

            }


            // Debug.Log("Block size: " + blockWidth + " x " +
            //    blockHeight);

            // debug to find middle screen bug
            // Debug.Log("ScreenTop: " + ScreenUtils.ScreenTop);
            // Debug.Log("ScreenBottom: " + ScreenUtils.ScreenBottom);
            //Debug.Log("startY: " + startY);
            // Debug.Log("blockWidth: " + blockWidth + " columns: " + columns);
            // Debug.Log("screenWidth: " + screenWidth + " ScreenLeft: " + ScreenUtils.ScreenLeft + " ScreenRight: " + ScreenUtils.ScreenRight);      }
        }




    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// To randomize the spawning of the blocks by probability
    /// </summary>
    /// <param name="position"></param>
    private void PlaceBlock(Vector3 position)
    {
        int randomValue = Random.Range(0, 100);

        if (randomValue >= 0 && randomValue < 70)
        {
            Instantiate(standardblockPrefab, position,
                Quaternion.identity);
        }

        else if (randomValue >= 70 && randomValue < 90)
        {
            Instantiate(bonusblockPrefab, position,
                Quaternion.identity);
        }

        else if (randomValue >= 90 && randomValue < 95)
        {
            GameObject block = Instantiate(effectblockPrefab, position,
                Quaternion.identity);
            block.GetComponent<EffectBlock>().Effect =
               EffectName.Freezer;
        }
        else
        {
            GameObject block = Instantiate(effectblockPrefab, position,
                Quaternion.identity);
            block.GetComponent<EffectBlock>().Effect =
               EffectName.Speedup;
        }


    }
}
    


