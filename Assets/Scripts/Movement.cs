using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : MonoBehaviour
{
    Rigidbody2D rb2D;

    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    public void Move(Vector2 inputVector, float speed)
    {
        rb2D.linearVelocity = inputVector * speed;
    }
}
