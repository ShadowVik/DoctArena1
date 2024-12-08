using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class TilemapGenerator : MonoBehaviour
{
    public TileBase tile1;
    public TileBase tile2;
    public int width = 10;
    public int height = 10;

    [System.Serializable]
    public class Tile3
    {
        public TileBase tile;
        public int min;
        public int max;
        public string rule;
    }

    public List<Tile3> tile3List;

    private Tilemap tilemap;
    private System.Random rnd = new System.Random();

    void Awake()
    {
        tilemap = GetComponent<Tilemap>();
        GenerateTilemap();
    }

    void GenerateTilemap()
    {
        Vector3 bottomLeftWorld = Camera.main.ScreenToWorldPoint(Vector3.zero);
        Vector3Int origin = tilemap.WorldToCell(bottomLeftWorld);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                TileBase tileToUse = ((x + y) % 2 == 0) ? tile1 : tile2;
                tilemap.SetTile(new Vector3Int(x + origin.x, y + origin.y, 0), tileToUse);
            }
        }

        foreach (Tile3 tile3 in tile3List)
        {
            int totalTile3 = rnd.Next(tile3.min, tile3.max + 1);

            for (int i = 0; i < totalTile3; i++)
            {
                Vector3Int tile3Pos;

                do
                {
                    tile3Pos = new Vector3Int(rnd.Next(0, width) + origin.x, rnd.Next(0, height) + origin.y, 0);
                } while (!CheckRule(tile3.rule, tile3Pos, tile3.tile));

                tilemap.SetTile(tile3Pos, tile3.tile);
            }
        }
    }

    private bool CheckRule(string rule, Vector3Int pos, TileBase tile)
    {
        switch (rule)
        {
            case "Random":
                return true;
            case "Water":
                return CanPlaceWater(pos, tile);
            default:
                return true;
        }
    }

    private bool CanPlaceWater(Vector3Int pos, TileBase tile)
    {
        tilemap.SetTile(pos, tile); // Temporarily set the tile

        // Try to find a non-water tile
        Vector3Int startPos = new Vector3Int(-1, -1, 0);
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                TileBase t = tilemap.GetTile(new Vector3Int(x, y, 0));
                if (t != tile)
                {
                    startPos = new Vector3Int(x, y, 0);
                    break;
                }
            }

            if (startPos.x != -1 && startPos.y != -1)
            {
                break;
            }
        }

        // If there are no non-water tiles, the map is already fully flooded
        if (startPos.x == -1 && startPos.y == -1)
        {
            tilemap.SetTile(pos, null); // Revert the tile
            return false;
        }

        // Perform a flood fill from the found position
        HashSet<Vector3Int> visited = new HashSet<Vector3Int>();
        FloodFill(startPos, visited, tile);

        // Check if there are any non-water tiles that weren't reached by the flood fill
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int currentPos = new Vector3Int(x, y, 0);
                TileBase t = tilemap.GetTile(currentPos);
                if (t != tile && !visited.Contains(currentPos))
                {
                    // A non-water tile was found that wasn't reached by the flood fill, so the new tile would block off part of the map
                    tilemap.SetTile(pos, null); // Revert the tile
                    return false;
                }
            }
        }

        // The new tile does not block off part of the map
        tilemap.SetTile(pos, null); // Revert the tile
        return true;
    }

    private void FloodFill(Vector3Int pos, HashSet<Vector3Int> visited, TileBase water)
    {
        if (pos.x < 0 || pos.y < 0 || pos.x >= width || pos.y >= height)
        {
            return;
        }

        if (visited.Contains(pos))
        {
            return;
        }

        visited.Add(pos);

        TileBase t = tilemap.GetTile(pos);
        if (t == water)
        {
            return;
        }

        FloodFill(new Vector3Int(pos.x - 1, pos.y, 0), visited, water);
        FloodFill(new Vector3Int(pos.x + 1, pos.y, 0), visited, water);
        FloodFill(new Vector3Int(pos.x, pos.y - 1, 0), visited, water);
        FloodFill(new Vector3Int(pos.x, pos.y + 1, 0), visited, water);
    }
}
