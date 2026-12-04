using UnityEngine;
[RequireComponent(typeof(BoxCollider))]
public class FinishCollider : MonoBehaviour
{
    [SerializeField] private GameHUDController gameHUDController;
    [SerializeField] private string playerTag = "Player";
    private bool hasTriggered = false;
    private void Awake()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (other.CompareTag(playerTag) || other.transform.root.CompareTag(playerTag))
        {
            if (gameHUDController == null) return;

            if (!gameHUDController.HasPassedAllCheckpoints)
            {
                return;
            }
            hasTriggered = true;
            gameHUDController.FinishRace();
        }
    }
}