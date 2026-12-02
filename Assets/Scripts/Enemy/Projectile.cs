using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    Vector2 direction;
    float speed;
    Rigidbody2D rb2D;

    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();

        Destroy(gameObject, 7f);
    }

    // Call after instantiating the projectile to set its direction and speed
    public void Initialise(Vector2 direction, float speed)
    {
        this.direction = direction;
        this.speed = speed;
    }

    void FixedUpdate()
    {
        rb2D.linearVelocity = direction * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerDeath>().Death();
            Debug.Log("HIT");
        }
    }
}
