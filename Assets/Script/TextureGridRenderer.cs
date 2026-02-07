using UnityEngine;
using UnityEngine.UI;

public class TextureGridRenderer : MonoBehaviour
{


    [SerializeField] private GridManager grid;
    [SerializeField] private RawImage displayImage; // Assign a UI RawImage here

    private Texture2D texture;
    private Color32[] clearColor;
    public Color32 pieceColor = Color.red;

    void Start()
    {
        // Create a texture where 1 pixel = 1 grid cell
        texture = new Texture2D(grid.Width, grid.Height);
        texture.filterMode = FilterMode.Point; // Crucial for that sharp "Sand" look
        texture.wrapMode = TextureWrapMode.Clamp;

        displayImage.texture = texture;

        // Match the RawImage aspect ratio to your grid
        displayImage.rectTransform.sizeDelta = new Vector2(grid.Width, grid.Height);
    }

    // Call this at the end of GameManager's Update()
    public void UpdateTexture()
    {
        // We loop through every cell to decide exactly what the player sees
        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                CellType type = grid.GetCell(x, y);

                // If the cell is Empty, we force it to be transparent
                // This hides any "ghost" colors left behind by the simulation
                if (type == CellType.Empty)
                {
                    texture.SetPixel(x, y, new Color32(0, 0, 0, 0));
                }
                else
                {
                    // Otherwise, draw the actual sand color
                    texture.SetPixel(x, y, grid.GetCellColor(x, y));
                }
            }
        }

        // After manually painting the pixels, push the changes to the GPU
        texture.Apply();
    }
}