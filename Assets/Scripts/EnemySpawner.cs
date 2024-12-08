using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public class EnemySpawnData
{
    public GameObject enemyPrefab;
    public int numberOfEnemies; // Number of enemies to spawn of this type
}

public class EnemySpawner : MonoBehaviour
{
    public List<EnemySpawnData> enemiesToSpawn;
    public Tilemap tilemap;
    public CharacterSpawner characterSpawner;
    public List<Vector3Int> enemyPositions = new List<Vector3Int>();

    void Start()
    {
        foreach (EnemySpawnData enemyData in enemiesToSpawn)
        {
            for (int i = 0; i < enemyData.numberOfEnemies; i++)
            {
                SpawnEnemyAtRandomTile(enemyData);
            }
        }
    }

    void SpawnEnemyAtRandomTile(EnemySpawnData enemyData)
    {
        Vector3Int randomTilePosition;
        do
        {
            randomTilePosition = new Vector3Int(Random.Range(0, tilemap.cellBounds.xMax), Random.Range(0, tilemap.cellBounds.yMax), 0);
        }
        while (characterSpawner.characterPositions.Contains(randomTilePosition) || enemyPositions.Contains(randomTilePosition));

        enemyPositions.Add(randomTilePosition);
        Vector3 spawnPosition = tilemap.GetCellCenterWorld(randomTilePosition);
        Instantiate(enemyData.enemyPrefab, spawnPosition, Quaternion.identity);
    }
}
