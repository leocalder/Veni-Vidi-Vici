using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    [SerializeField] CinemachineImpulseSource playerImpulseSource;
    [SerializeField] float camShakeMagnitude = 0.8f;

    public static HitStop Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void TriggerHitStop(float duration, Vector2 lungeDirection)
    {
        StartCoroutine(HitStopCoroutine(duration, lungeDirection));
    }

    private IEnumerator HitStopCoroutine(float duration, Vector2 lungeDirection)
    {
        yield return new WaitForFixedUpdate(); // Wait for the current frame to finish (player's slash)
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;

        playerImpulseSource.GenerateImpulseWithVelocity(lungeDirection * camShakeMagnitude); // Directional camera shake
    }
}
