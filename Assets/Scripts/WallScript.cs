using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class BreakableWall : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private RunScript runScript;

    [Header("Filtro y Efectos")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private GameObject breakParticlesPrefab; 
    [SerializeField] private AudioClip breakSound;           

    private bool isBroken = false;

    private void Start()
    {
        if (runScript == null)
            runScript = FindFirstObjectByType<RunScript>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (isBroken) return;
        if (collision.gameObject.CompareTag(playerTag) || collision.transform.root.CompareTag(playerTag))
        {
            TryBreakWall();
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        if (isBroken) return;
        if (collision.gameObject.CompareTag(playerTag) || collision.transform.root.CompareTag(playerTag))
        {
            TryBreakWall();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (isBroken) return;

        if (other.CompareTag(playerTag) || other.transform.root.CompareTag(playerTag))
        {
            TryBreakWall();
        }
    }

    private void TryBreakWall()
    {
        if (runScript == null) return;

        if (runScript.IsBoosting)
        {
            BreakWall();
        }
    }

    private void BreakWall()
    {
        isBroken = true;

        if (breakParticlesPrefab != null)
        {
            Instantiate(breakParticlesPrefab, transform.position, transform.rotation);
        }

        if (breakSound != null)
        {
            AudioSource.PlayClipAtPoint(breakSound, transform.position);
        }

        Destroy(gameObject);
    }
}