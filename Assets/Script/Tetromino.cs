using UnityEngine;

public enum ShapeType { Rectangle, ZShape, LShape, NonRotatable }

public class Tetromino : MonoBehaviour
{
    [Header("Piece Identity")]
    public ShapeType shapeType;
    public Color32 pieceColor = Color.yellow;

    [Header("Rotation Reference")]
    public Transform pivot; // Drag your Empty Parent Pivot here

    [Header("Wall Boundaries")]
    public float leftWallX = -2.2f;
    public float rightWallX = 1.7f;

    [HideInInspector] public Vector2Int[] blockOffsets;
    //private int rotationStep = 0;


    private void Awake()
    {
        // 1. Disable individual SpriteRenderers for the sand simulation logic
        SpriteRenderer[] childSprites = GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer sr in childSprites) sr.enabled = false;

        // 2. Initial calculation of offsets before any movement
        UpdateGridOffsets();
    }

    private void OnMouseDown() => Rotate();

    public void SetColor(Color32 newColor)
    {
        this.pieceColor = newColor; // Update internal logic color

        // Update visuals
        SpriteRenderer[] sprites = GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer sr in sprites)
        {
            sr.color = newColor;
        }
    }
    public void Rotate()
    {
        if (shapeType == ShapeType.NonRotatable) return;

        float currentZ = pivot.localEulerAngles.z;
        float targetZ = 0;

        if (shapeType == ShapeType.Rectangle || shapeType == ShapeType.ZShape)
        {
       
            targetZ = (Mathf.Approximately(currentZ, 0f) || Mathf.Approximately(currentZ, 360f)) ? 90f : 0f;
        }
        else if (shapeType == ShapeType.LShape)
        {
            targetZ = (currentZ + 90f) % 360f;
        }

        pivot.localRotation = Quaternion.Euler(0, 0, targetZ);
        UpdateGridOffsets();
    }

    public void UpdateGridOffsets()
    {
        if (pivot == null) return;

 
        Transform[] children = pivot.GetComponentsInChildren<Transform>();


        blockOffsets = new Vector2Int[children.Length - 1];

        int index = 0;
        foreach (Transform child in children)
        {
            if (child == pivot) continue;

            Vector3 relativePos = transform.InverseTransformPoint(child.position);

            blockOffsets[index] = new Vector2Int(
                Mathf.RoundToInt(relativePos.x / 0.1f),
                Mathf.RoundToInt(relativePos.y / 0.1f)
            );
            index++;
        }
    }
}