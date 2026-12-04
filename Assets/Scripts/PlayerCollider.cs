using System.Collections;
using UnityEngine;

public class PlayerCollider : MonoBehaviour
{
    [SerializeField] private string obstacleTag = "Obstacle";
    [Range(0.1f, 0.9f)]
    [SerializeField] private float speedMultiplierOnHit = 0.4f; 
    [SerializeField] private float slowdownDuration = 1.2f;     
    [SerializeField] private float hitCooldown = 1.5f;         

    private bool isSlowed = false;
    private float lastHitTime = -10f;
    public float CurrentSpeedMultiplier => isSlowed ? speedMultiplierOnHit : 1f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(obstacleTag))
        {
            TriggerSlowdown();
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag(obstacleTag))
        {
            TriggerSlowdown();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(obstacleTag))
        {
            TriggerSlowdown();
        }
    }
    private void TriggerSlowdown()
    {
        if (Time.time - lastHitTime < hitCooldown) return;

        lastHitTime = Time.time;
        StopAllCoroutines();
        StartCoroutine(SlowdownRoutine());
    }
    private IEnumerator SlowdownRoutine()
    {
        isSlowed = true;
        yield return new WaitForSeconds(slowdownDuration);
        isSlowed = false;
    }
}