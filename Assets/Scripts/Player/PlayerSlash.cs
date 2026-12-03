using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerSlash : MonoBehaviour
{
    [SerializeField] Animator playerAnimator;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] float slashCastRadius = 0.5f;
    [SerializeField] SlashTrail slashTrailPrefab; // Prefab for the slash effect
    [SerializeField] AudioClip slashAudio;

    Rigidbody2D rb2D;

    Collider2D playerCollider;

    float maxLungeDistance = 5f; // Adjust the max distance as needed

    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
            Slash(mouseWorldPos);
        }
    }

    void Slash(Vector2 mouseWorldPos)
    {
        Vector2 playerCenter = playerCollider.bounds.center;

        Vector2 playerToMouse = mouseWorldPos - playerCenter;
        Vector2 lungeDirection = playerToMouse.normalized;
        float lungeDistance = Mathf.Min(playerToMouse.magnitude, maxLungeDistance);

        // Teleport to new position after lunge
        Vector2 newPosition = rb2D.position + lungeDirection * lungeDistance;
        rb2D.position = newPosition;

        // Set centers
        Vector2 oldCenter = playerCenter;
        Vector2 newCenter = oldCenter + lungeDirection * lungeDistance;

        // Store enemies in the lunge path
        RaycastHit2D[] hitEnemies = Physics2D.CircleCastAll(oldCenter, slashCastRadius, lungeDirection, lungeDistance, enemyLayer);

        // Kill hit enemies
        foreach (RaycastHit2D hitEnemy in hitEnemies)
        {
            if (hitEnemy.collider.gameObject.TryGetComponent<EnemyDeath>(out EnemyDeath enemyDeath))
            {
                enemyDeath.Death(lungeDirection);
            }
        }

        // If enemies were hit, play effects
        if (hitEnemies.Length > 0)
        {
            HitStop.Instance.TriggerHitStop(0.05f, lungeDirection);
        }

        // Instantiate slash effect at the player's position, tiled to cover the lunge distance
        Quaternion slashRotation = Quaternion.Euler(0, 0, Mathf.Atan2(lungeDirection.y, lungeDirection.x) * Mathf.Rad2Deg - 90f);
        SlashTrail slashTrail = Instantiate(slashTrailPrefab, oldCenter, slashRotation);
        slashTrail.SetLength(lungeDistance);
        Destroy(slashTrail.gameObject, 0.5f);

        // Play animation
        if (lungeDirection.x > 0)
        {
            playerAnimator.SetTrigger("lungeRight");
        }
        else
        {
            playerAnimator.SetTrigger("lungeLeft");
        }

        // Play slash audio
        AudioManager.Instance.PlaySFX(slashAudio);
    }
}