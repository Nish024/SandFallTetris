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
    [SerializeField] private GameObject[] tetrominoPrefabs;
    [SerializeField] private LineDetector lineDetector;
    [SerializeField] private GameOverHandler gameOverHandler;
    [SerializeField] private Transform limitLine;
    [SerializeField] private Transform blockParent;

    private float spawnTime; 

    [Header("UI References")]
    public SpriteRenderer nextBlockPreview;

    [Header("Movement Settings")]
    [SerializeField] private float gravitySpeed = 1.5f;
    [SerializeField] private float fastFallSpeed = 15f;
    [SerializeField] private float horizontalSmoothness = 25f;

    [Header("Spawn Settings")]
    [SerializeField] private int spawnRowOffset = 10;
    [SerializeField] private int spawnColumnOffset = -5;

    [Header("Hard Drop Settings")]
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
        if (isHardDropping) return; // Disable control during hard drop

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
                RotateActiveTetromino();
        }
        else if (Input.GetMouseButtonDown(1))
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
                    TryMove(new Vector2Int(moveDir, 0));

                lastMousePos.x += steps * grid.CellSize;
            }
        }
    }

    private void HardDrop()
    {
        isHardDropping = true;
    }

    private void ApplyGravity()
    {
        float currentSpeed = gravitySpeed;
        if (isHardDropping) currentSpeed = hardDropSpeed;
        else if (isFastFalling) currentSpeed = fastFallSpeed;

        Vector3 gravityDir = (blockParent != null) ? -blockParent.up : Vector3.down;
        Vector3 nextPos = targetWorldPos + gravityDir * currentSpeed * Time.deltaTime;

        if (CheckCollision(nextPos))
        {
            // Spawn immunity: newly spawned pieces cannot lock immediately
            if (Time.time < spawnTime + 0.5f)
                return;

            LockPiece();
        }
        else
        {
            targetWorldPos = nextPos;
        }
    }

    private void TryMove(Vector2Int direction)
    {
        Vector3 moveDir3D = (blockParent != null) ? blockParent.right * direction.x : Vector3.right * direction.x;
        Vector3 nextPos = targetWorldPos + moveDir3D * grid.CellSize;

        if (!IsInsideGrid(nextPos)) return;
        if (!CheckCollision(nextPos)) targetWorldPos = nextPos;
    }

    private bool IsInsideGrid(Vector3 worldPos)
    {
        Vector2Int baseGridPos = grid.WorldToGrid(worldPos);

        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            int targetX = baseGridPos.x + offset.x;
            int targetY = baseGridPos.y + offset.y;

            // Allow above top of grid but not outside sides or below bottom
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

                    // Wall / floor collision
                    if (targetX < 0 || targetX >= grid.Width || targetY < 0)
                        return true;

                    // Ignore cells above grid height (spawn area sky)
                    if (targetY >= grid.Height)
                        continue;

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
        isFastFalling = false;
        isHardDropping = false;

        Vector2Int baseGridPos = grid.WorldToGrid(targetWorldPos);

        // Convert the tetromino area into sand
        foreach (Vector2Int offset in activeTetromino.blockOffsets)
        {
            int centerX = baseGridPos.x + offset.x;
            int centerY = baseGridPos.y + offset.y;

            for (int x = -2; x <= 2; x++)
            {
                for (int y = -2; y <= 2; y++)
                {
                    if (grid.IsInsideGrid(centerX + x, centerY + y))
                        grid.SetCell(centerX + x, centerY + y, CellType.Sand, activeTetromino.pieceColor);
                }
            }
        }

        lastOccupiedCells.Clear();

        if (lineDetector != null && lineDetector.gameObject.activeInHierarchy)
            StartCoroutine(WaitAndCheckLines(activeTetromino.pieceColor));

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

        int safeX = (grid.Width / 2) + spawnColumnOffset;
        int safeY = grid.Height - spawnRowOffset;

        Vector3 snappedSpawn = grid.GridToWorld(safeX, safeY);
        go.transform.position = snappedSpawn;

        activeTetromino = go.GetComponent<Tetromino>();
        activeTetromino.SetColor(colorToSpawn);
        targetWorldPos = snappedSpawn;
        spawnTime = Time.time;

        // If the spawn area is already occupied -> Game Over
        if (CheckCollision(snappedSpawn))
        {
            Debug.Log("Spawn Blocked! Game Over.");
            gameOverHandler.ProcessGameOver(activeTetromino);
            this.enabled = false;
        }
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
        if (nextBlockPreview != null)
            nextBlockPreview.color = nextColor;
    }

    private void UpdateGridVisuals()
    {
        foreach (Vector2Int pos in lastOccupiedCells)
            grid.SetCell(pos.x, pos.y, CellType.Empty, new Color32(0, 0, 0, 0));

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
        if (activeTetromino != null)
            activeTetromino.Rotate();
    }
}
