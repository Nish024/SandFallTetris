using UnityEngine;

public class Tetromino : MonoBehaviour
{
    [Header("Prototype Wall Limits")]
    public float leftWallX = -1.7f;
    public float rightWallX = 1.7f;

    [HideInInspector] public Vector2Int[] blockOffsets;

    public void Awake()
    {
        // Automatically calculate offsets based on children you place in the editor
        // This lets you visually design the shape!
        CalculateOffsetsFromChildren();
    }

    public void CalculateOffsetsFromChildren()
    {
        int childCount = transform.childCount;
        blockOffsets = new Vector2Int[childCount];

        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(i);
            // Round local position to nearest grid units
            int x = Mathf.RoundToInt(child.localPosition.x / 0.1f); // Using your 0.1 CellSize
            int y = Mathf.RoundToInt(child.localPosition.y / 0.1f);
            blockOffsets[i] = new Vector2Int(x, y);
        }
    }

    public void Rotate()
    {
        // Rotate the math offsets
        for (int i = 0; i < blockOffsets.Length; i++)
        {
            int x = blockOffsets[i].x;
            int y = blockOffsets[i].y;
            blockOffsets[i].x = -y;
            blockOffsets[i].y = x;
        }

        // Rotate the visual children so they match
        transform.Rotate(0, 0, 90);
    }
}