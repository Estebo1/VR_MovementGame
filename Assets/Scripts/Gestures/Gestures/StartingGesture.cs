using UnityEngine;

public class StartingGesture : Gesture
{
    [SerializeField] private float hipSideOffsetX = 0.25f;

    protected override void CalculateColliderDistance()
    {
        if (rightColliders != null && rightColliders.Length > 0 && rightColliders[0] != null)
        {
            float y = PlayerData.GetCalibratedY(porcentHandDistanceRight, true);
            float z = PlayerData.GetCalibratedZ(distanceToBodyZ, true);
            float x = PlayerData.GetCalibratedZ(hipSideOffsetX, true); // Escala proporcionalmente

            rightColliders[0].transform.localPosition = new Vector3(x, y, z);
        }

        if (leftColliders != null && leftColliders.Length > 0 && leftColliders[0] != null)
        {
            float y = PlayerData.GetCalibratedY(porcentHandDistanceLeft, false);
            float z = PlayerData.GetCalibratedZ(distanceToBodyZ, false);
            float x = -PlayerData.GetCalibratedZ(hipSideOffsetX, false); 

            leftColliders[0].transform.localPosition = new Vector3(x, y, z);
        }
    }
}
