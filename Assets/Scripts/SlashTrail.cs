using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SlashTrail : MonoBehaviour
{
    SpriteRenderer spriteRenderer;

    float trailLength = 0; // Taken from PlayerSlash because each slash is different

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetLength(float length)
    {
        trailLength = length;
    }

    // Updates trail's width and length (tiled) accordingly
    private void LateUpdate()
    {
        spriteRenderer.size = new Vector2(spriteRenderer.sprite.bounds.size.x, trailLength - 0.6f);
    }
}
