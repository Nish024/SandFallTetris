using UnityEngine;
using static GridManager;

public class test : MonoBehaviour
{
    #region References
    public GridManager grid;
    public Camera mainCamera;
    #endregion

    #region Unity Lifecycle
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            SpawnSand();
        }
    }
    #endregion

    #region Input Logic
    void SpawnSand()
    {
        Vector2 worldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);

        int x = Mathf.FloorToInt((worldPos.x - grid.Origin.x) / grid.CellSize);
        int y = Mathf.FloorToInt((worldPos.y - grid.Origin.y) / grid.CellSize);

        grid.SetCell(x, y, CellType.Sand);
    }
    #endregion
}
