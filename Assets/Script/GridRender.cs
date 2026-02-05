using UnityEngine;

public class GridRender : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;
    [SerializeField] private GameObject cellPrefab;

    private SpriteRenderer[,] renderers;

  

    void Start()
    {
        renderers = new SpriteRenderer[gridManager.Width, gridManager.Height];

        for (int x = 0; x < gridManager.Width; x++)
        {
            for (int y = 0; y < gridManager.Height; y++)
            {
                GameObject cell = Instantiate(cellPrefab, transform);
                cell.transform.position = gridManager.GridToWorld(x, y);
                cell.transform.localScale = Vector3.one * gridManager.CellSize;

                renderers[x, y] = cell.GetComponent<SpriteRenderer>();
                renderers[x, y].color = Color.clear;
            }
        }
    }

    /*void LateUpdate()
    {
        for (int x = 0; x < gridManager.Width; x++)
        {
            for (int y = 0; y < gridManager.Height; y++)
            {
                renderers[x, y].color = GetColor(gridManager.GetCell(x, y));
            }
        }
    }

    private Color GetColor(CellType type)
    {
        return type switch
        {
            CellType.FallingBlock => Color.green,
            CellType.Sand => Color.yellow,
            CellType.Solid => Color.blue,
            _ => Color.clear
        };
    }*/
}
