using System.Linq;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

// Each room needs to follow some rules:
// 1. It must have a collider that is set to "Is Trigger" and covers the entire room (320x180)
// 2. It's pivot must be in its center
// 3. Each room must align to the grid (20x11.25) so that the player can move between rooms seamlessly
public class Room : MonoBehaviour
{
    Enemy[] enemies;
    [SerializeField] Transform cameraTarget;
    [SerializeField] EdgeCollider2D lockBoundary;
    [SerializeField] Animator lockBoundaryVisualAnimator;
    [SerializeField] Animator clearReveal;

    int deadEnemyCount = 0;

    void Awake()
    {
        enemies = GetComponentsInChildren<Enemy>();
    }

    void Start()
    {
        lockBoundary.gameObject.SetActive(false);
    }

    // Called when room is entered
    public void Enter()
    {
        cameraTarget.position = new Vector3(transform.position.x, transform.position.y, cameraTarget.position.z);

        foreach (Enemy enemy in enemies)
        {
            enemy.WakeUp();
        }

        if (deadEnemyCount != enemies.Length)
        {
            lockBoundaryVisualAnimator.SetTrigger("FadeIn");
            lockBoundary.gameObject.SetActive(true);
        }

        Debug.Log("Entering room: " + gameObject.name);
    }

    // Called when room is exited
    public void Exit()
    {


        Debug.Log("Exiting room: " + gameObject.name);
    }

    // Clamps any given point to the room's border (not actual border, slightly sized down)
    public Vector2 ClampToBoundaries(Vector2 point)
    {
        float margin = 1.8f;
        Vector2 centre = transform.position;

        float halfWidth = RoomManager.RoomWidth / 2 - margin;
        float halfHeight = RoomManager.RoomHeight / 2 - margin;

        float newPointX = Mathf.Clamp(point.x, centre.x - halfWidth, centre.x + halfWidth);
        float newPointY = Mathf.Clamp(point.y, centre.y - halfHeight, centre.y + halfHeight);

        return new Vector2(newPointX, newPointY);
    }

    public void OnEnemyDied()
    {
        deadEnemyCount++;

        if (deadEnemyCount == enemies.Length)
        {
            lockBoundary.gameObject.SetActive(false);
            lockBoundaryVisualAnimator.SetTrigger("FadeOut");

            if (clearReveal != null)
            {
                clearReveal.SetTrigger("Reveal");
            }
        }
    }
}
