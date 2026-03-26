using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WaterChecker : MonoBehaviour
{
    public LayerMask waterLayer;
    public Tilemap waterTilemap;          // Gán tilemap nước ở Inspector
    public float timeToRemove = 1f;       // Thời gian cần để xóa 1 tile

    private bool isInWater = false;
    private float drainTimer = 0f;
    private Vector3Int currentTilePos;

    void Update()
    {
        if (isInWater)
        {
            // Lấy vị trí tile hiện tại dưới player
            Vector3 worldPos = transform.position;
            currentTilePos = waterTilemap.WorldToCell(worldPos);

            if (waterTilemap.HasTile(currentTilePos))
            {
                drainTimer += Time.deltaTime;

                if (drainTimer >= timeToRemove)
                {
                    waterTilemap.SetTile(currentTilePos, null);  // Xóa tile
                    Debug.Log("💧 Tile nước bị xóa tại " + currentTilePos);
                    drainTimer = 0f;
                }
            }
        }
        else
        {
            drainTimer = 0f; // Reset khi rời khỏi nước
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & waterLayer) != 0)
        {
            isInWater = true;
            Debug.Log("🐟 Entered Water");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & waterLayer) != 0)
        {
            isInWater = false;
            Debug.Log("🐟 Exited Water");
        }
    }

    public bool IsInWater()
    {
        return isInWater;
    }
}