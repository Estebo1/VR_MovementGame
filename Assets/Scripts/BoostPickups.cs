using System.Collections;
using UnityEngine;

public class BoostPickups : MonoBehaviour
{
    [SerializeField] private GestureManager gestureManager;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float respawnDelay = 3f;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private AudioClip pickupSound;

    private Collider pickupCollider;
    private Renderer[] renderers;
    private bool isAvailable = true;

    private void Awake()
    {
        pickupCollider = GetComponent<Collider>();
        pickupCollider.isTrigger = true;
        renderers = GetComponentsInChildren<Renderer>();
    }

    private void Update()
    {
        if (!isAvailable) return;
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isAvailable) return;

        if (other.CompareTag(playerTag) || other.transform.root.CompareTag(playerTag))
        {
            if (gestureManager == null || gestureManager.HasBoostCharge) return;
            gestureManager.GrantBoostCharge();
            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }

            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {
        SetPickupVisible(false);
        yield return new WaitForSeconds(respawnDelay);
        SetPickupVisible(true);
    }

    private void SetPickupVisible(bool visible)
    {
        isAvailable = visible;
        if (pickupCollider != null) pickupCollider.enabled = visible;

        foreach (Renderer rend in renderers)
        {
            if (rend != null) rend.enabled = visible;
        }
    }
}