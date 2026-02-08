using UnityEngine;
using UnityEngine.UI;

public class TextureGridRenderer : MonoBehaviour
{
    [SerializeField] private GridManager grid;
    [SerializeField] private RawImage displayImage;

    private Texture2D texture;
    private Color32[] clearColor;
    public Color32 pieceColor = Color.red;

    private void Start()
    {
        // 1 pixel = 1 grid cell
        texture = new Texture2D(grid.Width, grid.Height);
        texture.filterMode = FilterMode.Point;   // Keeps pixels sharp
        texture.wrapMode = TextureWrapMode.Clamp;

        displayImage.texture = texture;

        // Match UI size to grid size
        displayImage.rectTransform.sizeDelta = new Vector2(grid.Width, grid.Height);
    }

    public void UpdateTexture()
    {
        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                CellType type = grid.GetCell(x, y);

                if (type == CellType.Empty)
                {
                    // Transparent pixel for empty cells
                    texture.SetPixel(x, y, new Color32(0, 0, 0, 0));
                }
                else
                {
                    // Draw sand/block color
                    texture.SetPixel(x, y, grid.GetCellColor(x, y));
                }
            }
        }

        // Upload pixel changes to GPU
        texture.Apply();
    }
}