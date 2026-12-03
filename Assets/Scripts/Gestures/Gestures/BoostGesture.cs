using UnityEngine;

public class BoostGesture : Gesture
{
    [SerializeField] private float shoulderSideOffsetX = 0.20f;
    [SerializeField] private float pushStartZ = 0.20f; 
    [SerializeField] private float pushEndZ = 0.55f;   

    protected override void CalculateColliderDistance()
    {
        // Mano derecha
        if (rightColliders != null)
        {
            float y = PlayerData.GetCalibratedY(porcentHandDistanceRight, true);
            float x = PlayerData.GetCalibratedZ(shoulderSideOffsetX, true);
            float startZ = PlayerData.GetCalibratedZ(pushStartZ, true);
            float endZ = PlayerData.GetCalibratedZ(pushEndZ, true);

            for (int i = 0; i < rightColliders.Length; i++)
            {
                if (rightColliders[i] == null) continue;

                float t = (rightColliders.Length > 1) ? (float)i / (rightColliders.Length - 1) : 1f;
                float z = Mathf.Lerp(startZ, endZ, t);

                rightColliders[i].transform.localPosition = new Vector3(x, y, z);
            }
        }

        if (leftColliders != null)
        {
            float y = PlayerData.GetCalibratedY(porcentHandDistanceLeft, false);
            float x = -PlayerData.GetCalibratedZ(shoulderSideOffsetX, false);
            float startZ = PlayerData.GetCalibratedZ(pushStartZ, false);
            float endZ = PlayerData.GetCalibratedZ(pushEndZ, false);
            for (int i = 0; i < leftColliders.Length; i++)
            {
                if (leftColliders[i] == null) continue;

                float t = (leftColliders.Length > 1) ? (float)i / (leftColliders.Length - 1) : 1f;
                float z = Mathf.Lerp(startZ, endZ, t);

                leftColliders[i].transform.localPosition = new Vector3(x, y, z);
            }
        }
    }
}