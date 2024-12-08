using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public class CharacterSpawnData
{
    public GameObject characterPrefab;
    public Vector3Int spawnTilePosition;
}

public class CharacterSpawner : MonoBehaviour
{
    public List<CharacterSpawnData> charactersToSpawn;
    public Tilemap tilemap;
    public List<Vector3Int> characterPositions = new List<Vector3Int>();

    void Start()
    {
        foreach (CharacterSpawnData characterData in charactersToSpawn)
        {
            SpawnCharacterAtTile(characterData);
            characterPositions.Add(characterData.spawnTilePosition);
        }
    }

    void SpawnCharacterAtTile(CharacterSpawnData characterData)
    {
        Vector3 spawnPosition = tilemap.GetCellCenterWorld(characterData.spawnTilePosition);
        Instantiate(characterData.characterPrefab, spawnPosition, Quaternion.identity);
    }
}
