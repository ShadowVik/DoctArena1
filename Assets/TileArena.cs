using UnityEngine;

public class TileArena : MonoBehaviour
{
    public GameObject tilePrefab;
    public int width = 10;
    public int height = 10;
    public float tileSize = 1.0f;

    void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameObject tile = Instantiate(tilePrefab, transform);
                float posX = x * tileSize;
                float posY = y * tileSize;
                tile.transform.position = new Vector2(posX, posY);
            }
        }
    }
}
