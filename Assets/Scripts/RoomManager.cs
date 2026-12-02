using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [SerializeField] Collider2D playerCollider;

    Dictionary<Vector2Int, Room> rooms = new Dictionary<Vector2Int, Room>();
    Room currentRoom;

    public const float RoomWidth = 20f;
    public const float RoomHeight = 11.25f;

    void Start()
    {
        Room[] _rooms = FindObjectsByType<Room>(FindObjectsSortMode.None);

        foreach (Room room in _rooms)
        {
            Vector2Int cell = WorldToCell(room.transform.position);

            if (!rooms.TryAdd(cell, room))
            {
                Debug.LogWarning("Attempted to assign a cell that already exists.");
            }
        }
    }

    void Update()
    {
        Vector2Int playerCell = WorldToCell(playerCollider.bounds.center);

        if (rooms.TryGetValue(playerCell, out Room room))
        {
            if (room != currentRoom)
            {
                currentRoom?.Exit();

                currentRoom = room;

                currentRoom.Enter();
            }
        }
    }

    Vector2Int WorldToCell(Vector2 worldPosition)
    {
        int cellX = Mathf.RoundToInt(worldPosition.x / RoomWidth);
        int cellY = Mathf.RoundToInt(worldPosition.y / RoomHeight);

        return new Vector2Int(cellX, cellY);
    }
}
