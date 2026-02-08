using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private List<Vector2Int> lastOccupiedCells = new List<Vector2Int>();

    [Header("References")]
    [SerializeField] private GridManager grid;
    [SerializeField] private TextureGridRenderer textureRenderer;
    //[SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject[] tetrominoPrefabs;
    [SerializeField] private LineDetector lineDetector;
    [SerializeField] private GameOverHandler gameOverHandler;
    [SerializeField] private Transform limitLine;

    [SerializeField] private Transform blockParent;
    private float spawnTime; // Tracks exactly when the block was born

    [Header("UI References")]
    public SpriteRenderer nextBlockPreview;

    [Header("Movement Settings")]
    [SerializeField] private float gravitySpeed = 1.5f;
    [SerializeField] private float fastFallSpeed = 15f;
    [SerializeField] private float horizontalSmoothness = 25f;

    [Header("Spawn Settings")]
    [SerializeField] private int spawnRowOffset = 10;

    // NEW: Allows you to nudge the spawn Left (-) or Right (+)
    [SerializeField] private int spawnColumnOffset = -5;

    // --- MISSING VARIABLES 2 & 3: Hard Drop Settings ---
    [SerializeField] private float hardDropSpeed = 40f;
    private bool isHardDropping = false;

    [Header("Difficulty Color Lists")]
    public Color32[] easyColors;
    public Color32[] mediumColors;
    public Color32[] hardColors;

    [Header("Debug")]
    public bool useDebugDifficulty = false;
    public Difficulty debugDifficulty = Difficulty.Easy;

    private Tetromino activeTetromino;
    private Vector3 targetWorldPos;
    private Vector2 lastMousePos;
    private bool isFastFalling = false;
    private Color32 nextColor;

    private void Awake() => Instance = this;

    private void Start()
    {
        // Initialize Next Color
        nextColor = GetRandomColor();
        UpdatePreviewUI();
        SpawnRandom();
    }

    private void Update()
    {
        if (activeTetromino == null) return;

        HandleInput();
        ApplyGravity();

        if (!this.enabled) return;

        // Smooth movement
        activeTetromino.transform.position = Vector3.Lerp(
            activeTetromino.transform.position,
            targetWorldPos,
            Time.deltaTime * horizontalSmoothness
        );

        UpdateGridVisuals();
        textureRenderer.UpdateTexture();
    }

    private void HandleInput()
    {
        // DISABLE INPUT during Hard Drop to prevent glitching
        if (isHardDropping) return;

        if (Input.GetMouseButtonDown(0))
        {
            lastMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            isFastFalling = false;
        }

        if (Input.GetMouseButtonUp(0))
        {
            Vector2 releasePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float dragDistance = Vector2.Distance(lastMousePos, releasePos);

            if (dragDistance < 0.2f)
            {
                RotateActiveTetromino();
            }
        }
        else if (Input.GetMouseButtonDown(1)) // Right-click
        {
            HardDrop();
        }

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

    private void HardDrop()
    {
        // Just flip the switch for turbo speed!
        isHardDropping = true;
    }

    private void ApplyGravity()
    {
        float currentSpeed = gravitySpeed;
        if (isHardDropping) currentSpeed = hardDropSpeed;
        else if (isFastFalling) currentSpeed = fastFallSpeed;

        // Calculate Gravity Direction (Relative to rotation)
        Vector3 gravityDir = (blockParent != null) ? -blockParent.up : Vector3.down;
        Vector3 nextPos = targetWorldPos + gravityDir * currentSpeed * Time.deltaTime;

        if (CheckCollision(nextPos))
        {
            // --- THE FIX: SPAWN IMMUNITY ---
            // If the block is less than 0.5 seconds old, DO NOT LOCK IT.
            // This prevents the "Infinite Spawn Loop" at the top of the screen.
            if (Time.time < spawnTime + 0.5f)
            {
                // Just return! Do nothing. 
                // The block will stay alive and try to fall again next frame.
                return;
            }

            // If it is old enough, proceed to Lock logic
            LockPiece();
        }
        else
        {
            // No collision? Move normally.
            targetWorldPos = nextPos;
        }
    }

    private void TryMove(Vector2Int direction)
    {
        // Calculate move direction relative to rotation
        Vector3 moveDir3D = (blockParent != null) ? blockParent.right * direction.x : Vector3.right * direction.x;
        Vector3 nextPos = targetWorldPos + moveDir3D * grid.CellSize;

        // --- NEW BOUNDARY CHECK ---
        // Instead of asking the Tetromino, we ask the Grid!
        // We simulate the move and check if every block would still be inside the grid.
        if (!IsInsideGrid(nextPos))
            return;

        if (!CheckCollision(nextPos))
        {
            targetWorldPos = nextPos;
        }
    }

    // Helper function to check boundaries
    private bool IsInsideGrid(Vector3 worldPos)
    {
        Vector2Int baseGridPos = grid.WorldToGrid(worldPos);

        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            int targetX = baseGridPos.x + offset.x;
            int targetY = baseGridPos.y + offset.y;

            // Check Left/Right/Bottom walls
            // We allow Top (targetY >= Height) because blocks spawn at the top
            if (targetX < 0 || targetX >= grid.Width || targetY < 0)
                return false;
        }
        return true;
    }

    private bool CheckCollision(Vector3 worldPos)
    {
        Vector2Int baseGridPos = grid.WorldToGrid(worldPos);

        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            int centerX = baseGridPos.x + offset.x;
            int centerY = baseGridPos.y + offset.y;

            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    int targetX = centerX + x;
                    int targetY = centerY + y;

                    // 1. WALLS: Check Left, Right, and Bottom
                    // If x is out of bounds OR y is below zero -> COLLISION
                    if (targetX < 0 || targetX >= grid.Width || targetY < 0)
                        return true;

                    // 2. SKY: This is the fix!
                    // If targetY is above the grid height, it is Empty Sky. Ignore it.
                    if (targetY >= grid.Height)
                        continue;

                    // 3. BLOCKS: Only check grid content if we are actually inside the grid
                    if (grid.GetCell(targetX, targetY) != CellType.Empty &&
                        grid.GetCell(targetX, targetY) != CellType.FallingBlock)
                        return true;
                }
            }
        }
        return false;
    }

    private void LockPiece()
    {
        // Reset flags
        isFastFalling = false;
        isHardDropping = false;

        Vector2Int baseGridPos = grid.WorldToGrid(targetWorldPos);

        bool crossedLine = false;
        bool touchingSand = false;

        // --- STEP 1: CHECK LIMIT LINE & SAND ---
        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            // A. Check if we are physically above the Limit Line
            Vector3 squarePos = activeTetromino.transform.TransformPoint(
                 new Vector3(offset.x * 0.1f, offset.y * 0.1f, 0)
            );

            // Use Local Space to ignore rotation (Simple & Accurate)
            Vector3 localPos = limitLine.InverseTransformPoint(squarePos);

            if (localPos.y >= 0)
            {
                crossedLine = true;
            }

            // B. Check if we are actually sitting on a PILE (Sand or Floor)
            // We look 1 cell down to see what we landed on.
            int checkX = baseGridPos.x + offset.x;
            int checkY = baseGridPos.y + offset.y - 1;

            if (grid.IsInsideGrid(checkX, checkY))
            {
                // If we are touching Sand or another Block, we are truly stuck.
                if (grid.GetCell(checkX, checkY) == CellType.Sand ||
                    grid.GetCell(checkX, checkY) == CellType.StaticFlash)
                {
                    touchingSand = true;
                }
            }
            // Note: We don't check collision with walls here. 
            // Touching a wall high up is SAFE. Touching a sand pile high up is DEAD.
        }

        // --- STEP 2: VERDICT ---
        // Game Over ONLY if we are High Up AND Sitting on a Pile.
        // This allows you to rotate and slide against walls without instantly dying!
        if (crossedLine && touchingSand)
        {
            // Clean up visuals
            foreach (Vector2Int pos in lastOccupiedCells)
            {
                grid.SetCell(pos.x, pos.y, CellType.Empty, new Color32(0, 0, 0, 0));
            }
            textureRenderer.UpdateTexture();

            // Trigger Game Over
            gameOverHandler.ProcessGameOver(activeTetromino);
            return;
        }

        // --- STEP 3: CONVERT TO SAND (Normal Gameplay) ---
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
                        grid.SetCell(centerX + x, centerY + y, CellType.Sand, activeTetromino.pieceColor);
                    }
                }
            }
        }

        lastOccupiedCells.Clear();

        // Safety check before running Coroutine (prevents crash if Line is disabled)
        if (lineDetector != null && lineDetector.gameObject.activeInHierarchy)
        {
            StartCoroutine(WaitAndCheckLines(activeTetromino.pieceColor));
        }

        Destroy(activeTetromino.gameObject);
        SpawnRandom();
    }

    private IEnumerator WaitAndCheckLines(Color32 color)
    {
        yield return new WaitForSeconds(0.1f);
        lineDetector.CheckForLines(color);
    }

    public void SpawnRandom()
    {
        Color32 colorToSpawn = nextColor;
        nextColor = GetRandomColor();
        UpdatePreviewUI();

        int shapeIndex = Random.Range(0, tetrominoPrefabs.Length);

        GameObject go = Instantiate(tetrominoPrefabs[shapeIndex], blockParent);
        go.transform.localRotation = Quaternion.identity;

        // --- UPDATED POSITION LOGIC ---
        // 1. Calculate Center X + Your Manual Offset
        int safeX = (grid.Width / 2) + spawnColumnOffset;

        // 2. Calculate Top Y - Your Safety Buffer
        int safeY = grid.Height - spawnRowOffset;

        Vector3 snappedSpawn = grid.GridToWorld(safeX, safeY);
        // -------------------------------

        go.transform.position = snappedSpawn;

        activeTetromino = go.GetComponent<Tetromino>();
        activeTetromino.SetColor(colorToSpawn);
        targetWorldPos = snappedSpawn;

        spawnTime = Time.time;
    }

    private Color32 GetRandomColor()
    {
        Difficulty currentDiff = GameSettings.CurrentDifficulty;
        if (useDebugDifficulty) currentDiff = debugDifficulty;

        Color32[] currentPalette;
        switch (currentDiff)
        {
            case Difficulty.Easy: currentPalette = easyColors; break;
            case Difficulty.Medium: currentPalette = mediumColors; break;
            case Difficulty.Hard: currentPalette = hardColors; break;
            default: currentPalette = mediumColors; break;
        }
        return currentPalette[Random.Range(0, currentPalette.Length)];
    }

    private void UpdatePreviewUI()
    {
        if (nextBlockPreview != null) nextBlockPreview.color = nextColor;
    }

    private void UpdateGridVisuals()
    {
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

    public void RotateActiveTetromino()
    {
        if (activeTetromino != null) activeTetromino.Rotate();
        // You can add wall-kick logic here if needed, but basic rotation is fine for now
    }
}