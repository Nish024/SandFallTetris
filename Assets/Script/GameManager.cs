using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    // Change this line to match the rest of the script
    private List<Vector2Int> lastOccupiedCells = new List<Vector2Int>();

    [Header("References")]
    [SerializeField] private GridManager grid;
    [SerializeField] private TextureGridRenderer textureRenderer;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject[] tetrominoPrefabs;
    [SerializeField] private LineDetector lineDetector;


    [Header("Movement Settings")]
    [SerializeField] private float gravitySpeed = 1.5f;
    [SerializeField] private float fastFallSpeed = 15f;
    [SerializeField] private float horizontalSmoothness = 25f;

    private Tetromino activeTetromino;
    private Vector3 targetWorldPos;
    private Vector2 lastMousePos;
    private bool isFastFalling = false;

    private void Awake() => Instance = this;

    private void Start() => SpawnRandom();

    private void Update()
    {
        if (activeTetromino == null) return;

        HandleInput();
        ApplyGravity();

        activeTetromino.transform.position = Vector3.Lerp(
            activeTetromino.transform.position,
            targetWorldPos,
            Time.deltaTime * horizontalSmoothness
        );

        UpdateGridVisuals();

        // Push all changes to the texture at the end of the frame
        textureRenderer.UpdateTexture(); ;
    }

    private void HandleInput()
    {
        // 1. Start Touch/Click
        if (Input.GetMouseButtonDown(0))
        {
            lastMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            isFastFalling = false;
        }

        // 2. Tap to Rotate / Swipe to Fast Fall
        if (Input.GetMouseButtonUp(0))
        {
            Vector2 releasePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float dragDistance = Vector2.Distance(lastMousePos, releasePos);

            if (dragDistance < 0.2f)
            {
                RotateActiveTetromino();
            }
            else if (lastMousePos.y - releasePos.y > 1.0f) // Swipe down
            {
                isFastFalling = true;
            }
        }

        // 3. Drag Horizontal
        if (Input.GetMouseButton(0))
        {
            Vector2 currentMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float diffX = currentMousePos.x - lastMousePos.x;

            if (Mathf.Abs(diffX) >= grid.CellSize)
            {
                int steps = Mathf.RoundToInt(diffX / grid.CellSize);
                int moveDir = steps > 0 ? 1 : -1;

                for (int i = 0; i < Mathf.Abs(steps); i++)
                {
                    TryMove(new Vector2Int(moveDir, 0));
                }
                lastMousePos.x += steps * grid.CellSize;
            }
        }
    }

    private void ApplyGravity()
    {
        float speed = isFastFalling ? fastFallSpeed : gravitySpeed;
        Vector3 nextPos = targetWorldPos + Vector3.down * speed * Time.deltaTime;

        // Check if we hit something below
        if (CheckCollision(nextPos))
        {
            LockPiece();
        }
        else
        {
            targetWorldPos = nextPos;
        }
    }

    private void TryMove(Vector2Int direction)
    {
        Vector3 nextPos = targetWorldPos + new Vector3(direction.x * grid.CellSize, 0, 0);

        // Prototype Wall Check
        if (nextPos.x < activeTetromino.leftWallX || nextPos.x > activeTetromino.rightWallX)
            return;

        // Grid Check
        if (!CheckCollision(nextPos))
        {
            targetWorldPos = nextPos;
        }
    }
    public void SetActiveTetromino(Tetromino newPiece)
    {
        activeTetromino = newPiece;
        // We snap the target position to the spawn point to start the movement math correctly
        targetWorldPos = spawnPoint.position;
        isFastFalling = false;
    }

    private bool CheckCollision(Vector3 worldPos)
    {
        Vector2Int baseGridPos = grid.WorldToGrid(worldPos);

        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            int centerX = baseGridPos.x + offset.x;
            int centerY = baseGridPos.y + offset.y;

            // Check the same 3x3 area we use for drawing!
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    int targetX = centerX + x;
                    int targetY = centerY + y;

                    // If ANY part of the 3x3 block hits a wall or sand, it's a collision
                    if (targetX < 0 || targetX >= grid.Width || targetY < 0) return true;

                    if (grid.GetCell(targetX, targetY) != CellType.Empty &&
                        grid.GetCell(targetX, targetY) != CellType.FallingBlock)
                        return true;
                }
            }
        }
        return false;
    }

    public void RotateActiveTetromino()
    {
        Vector2Int[] originalOffsets = (Vector2Int[])activeTetromino.blockOffsets.Clone();
        activeTetromino.Rotate();

        // Simple Kick: if rotated position is invalid, revert
        if (CheckCollision(targetWorldPos))
        {
            activeTetromino.blockOffsets = originalOffsets;
        }
    }

    private void UpdateGridVisuals()
    {
        // 1. Clear previous positions
        foreach (Vector2Int pos in lastOccupiedCells)
        {
            grid.SetCell(pos.x, pos.y, CellType.Empty, new Color32(0, 0, 0, 0));
        }
        lastOccupiedCells.Clear();

        Vector2Int baseGridPos = grid.WorldToGrid(targetWorldPos);

        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            int centerX = baseGridPos.x + offset.x;
            int centerY = baseGridPos.y + offset.y;

            // Draw a 3x3 block of pixels for each cell so it looks solid!
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    int targetX = centerX + x;
                    int targetY = centerY + y;

                    if (grid.IsInsideGrid(targetX, targetY))
                    {
                        grid.SetCell(targetX, targetY, CellType.FallingBlock, activeTetromino.pieceColor);
                        lastOccupiedCells.Add(new Vector2Int(targetX, targetY));
                    }
                }
            }
        }
    }

    private void ClearFallingCells()
    {
        // OPTIMIZED: Instead of looping through the whole grid, 
        // we only clear the specific cells we stored in lastOccupiedCells
        foreach (Vector2Int pos in lastOccupiedCells)
        {
            // Use transparent color for Empty cells
            grid.SetCell(pos.x, pos.y, CellType.Empty, new Color32(0, 0, 0, 0));
        }
        lastOccupiedCells.Clear();
    }

    private void LockPiece()
    {
        isFastFalling = false;
        Vector2Int baseGridPos = grid.WorldToGrid(targetWorldPos);

        // Use a Color32 version of the piece color
        Color32 sandColor = activeTetromino.pieceColor;

        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            int centerX = baseGridPos.x + offset.x;
            int centerY = baseGridPos.y + offset.y;

            for (int x = -2; x <= 2; x++)
            {
                for (int y = -2; y <= 2; y++)
                {
                    if (grid.IsInsideGrid(centerX + x, centerY + y))
                    {
                        // PASS THE COLOR: Now the sand stays the same color as the block
                        grid.SetCell(centerX + x, centerY + y, CellType.Sand, activeTetromino.pieceColor);
                    }
                }
            }
        }

        // Clear tracking list because the block is gone
        lastOccupiedCells.Clear();
        // Trigger the path search using the color of the current piece
        lineDetector.CheckForLines(activeTetromino.pieceColor);
        StartCoroutine(WaitAndCheckLines(activeTetromino.pieceColor));
        Destroy(activeTetromino.gameObject);
        SpawnRandom();
    }

    private IEnumerator WaitAndCheckLines(Color32 color)
    {
        yield return new WaitForSeconds(0.05f); // Let it settle for 3 frames
        lineDetector.CheckForLines(color);
    }

    public void SpawnRandom()
    {
        int index = Random.Range(0, tetrominoPrefabs.Length);
        Vector2Int gridSpawn = grid.WorldToGrid(spawnPoint.position);
        Vector3 snappedSpawn = grid.GridToWorld(gridSpawn.x, gridSpawn.y);

        GameObject go = Instantiate(tetrominoPrefabs[index], snappedSpawn, Quaternion.identity);
        activeTetromino = go.GetComponent<Tetromino>();
        targetWorldPos = snappedSpawn;
    }
}