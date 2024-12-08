using UnityEngine;
using UnityEngine.Tilemaps;

public class DragAndTilt2D : MonoBehaviour
{
    public Tilemap tilemap;
    public EnemySpawner enemySpawner;
    public CharacterSpawner characterSpawner;
    private Vector3 mOffset;
    private float mZCoord;
    private float tiltAngle = 60f;
    private Vector3 previousPos;
    private Vector3Int previousCellPosition;

    void OnMouseDown()
    {
        mZCoord = Camera.main.WorldToScreenPoint(gameObject.transform.position).z;
        mOffset = gameObject.transform.position - GetMouseWorldPos();
        previousPos = transform.position;
        previousCellPosition = tilemap.WorldToCell(transform.position);
        characterSpawner.characterPositions.Remove(previousCellPosition);
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = mZCoord;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    void OnMouseDrag()
    {
        Vector3 currentPos = GetMouseWorldPos() + mOffset;
        Vector3Int cellPosition = tilemap.WorldToCell(currentPos);

        if (characterSpawner.characterPositions.Contains(cellPosition) || enemySpawner.enemyPositions.Contains(cellPosition))
        {
            return;
        }

        transform.position = currentPos;
        Vector3 dragDirection = (currentPos - previousPos).normalized;
        if (dragDirection.sqrMagnitude > 0f)
        {
            float tiltAroundY = -dragDirection.x * tiltAngle;
            float tiltAroundX = dragDirection.y * tiltAngle;
            Quaternion target = Quaternion.Euler(tiltAroundX, tiltAroundY, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * 5.0f);
        }
        previousPos = currentPos;
    }

    void OnMouseUp()
    {
        transform.rotation = Quaternion.identity;
        Vector3Int cellPosition = tilemap.WorldToCell(transform.position);
        if (!enemySpawner.enemyPositions.Contains(cellPosition))
        {
            transform.position = tilemap.GetCellCenterWorld(cellPosition);
            characterSpawner.characterPositions.Add(cellPosition);
        }
        else
        {
            transform.position = tilemap.GetCellCenterWorld(previousCellPosition);
            characterSpawner.characterPositions.Add(previousCellPosition);
        }
    }
}
