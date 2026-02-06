using UnityEngine;

public class Tetromino : MonoBehaviour
{
    [Header("Manual Cell Setup")]
    public GameObject[] cellObjects; // Drag your 9 child cells here
    public bool canRotate = true;

    [HideInInspector] public Vector2Int[] blockOffsets;
    public Color32 pieceColor = Color.red;

    public float leftWallX = -1.7f;
    public float rightWallX = 1.7f;

    private void Awake()
    {
        // Convert the dragged GameObjects into grid offsets once at the start
        blockOffsets = new Vector2Int[cellObjects.Length];

        for (int i = 0; i < cellObjects.Length; i++)
        {
            // Calculate distance from the parent pivot in grid units (0.1)
            int x = Mathf.RoundToInt(cellObjects[i].transform.localPosition.x / 0.1f);
            int y = Mathf.RoundToInt(cellObjects[i].transform.localPosition.y / 0.1f);
            blockOffsets[i] = new Vector2Int(x, y);
        }

        // Disable the SpriteRenderers so they don't draw double!
        SpriteRenderer[] childSprites = GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer sr in childSprites)
        {
            sr.enabled = false;
        }
    }

    public void Rotate()
    {
        if (!canRotate) return; // Exit immediately if rotation is disabled

        for (int i = 0; i < blockOffsets.Length; i++)
        {
            int x = blockOffsets[i].x;
            int y = blockOffsets[i].y;
            blockOffsets[i].x = -y;
            blockOffsets[i].y = x;
        }
        transform.Rotate(0, 0, 90);
    }
}