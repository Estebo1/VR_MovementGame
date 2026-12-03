using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance { get; private set; }
    private List<RecordEntry> topRecords = new List<RecordEntry>();
    public List<RecordEntry> TopRecords => topRecords;

    [Header("Referencias del XR Origin")]
    [SerializeField] private Transform headXR;
    [SerializeField] private Transform leftHandXR;
    [SerializeField] private Transform rightHandXR;

    [SerializeField] private float defaultArmReachDown = 0.65f;
    [SerializeField] private float defaultForwardOffset = 0.35f;
    [SerializeField] private float defaultSideOffset = 0.25f;

    private float leftArmDownReach;
    private float rightArmDownReach;
    private float calibratedHeadHeight;

    public float LeftArmDownReach => leftArmDownReach;
    public float RightArmDownReach => rightArmDownReach;
    public float CalibratedHeadHeight => calibratedHeadHeight;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadCalibration();
        RefreshRecordsFromStorage();
    }
    public void RefreshRecordsFromStorage()
    {
        topRecords = RecordsManager.GetRecords();
    }
    public static void SaveNewRecord(string playerName, float timeSeconds)
    {
        RecordsManager.AddRecord(playerName, timeSeconds);
        if (Instance != null)
        {
            Instance.RefreshRecordsFromStorage();
        }
    }
    public static List<RecordEntry> GetTopRecords()
    {
        if (Instance != null)
        {
            Instance.RefreshRecordsFromStorage();
            return Instance.topRecords;
        }
        return RecordsManager.GetRecords();
    }
    public void BindXRTransforms(Transform head, Transform leftHand, Transform rightHand)
    {
        headXR = head;
        leftHandXR = leftHand;
        rightHandXR = rightHand;
    }

    public static void SaveHandsPosition()
    {
        if (Instance == null || Instance.headXR == null) return;

        float currentHeadY = Instance.headXR.position.y;
        Instance.calibratedHeadHeight = currentHeadY;

        float leftReach = Instance.defaultArmReachDown;
        float rightReach = Instance.defaultArmReachDown;

        if (Instance.leftHandXR != null && Instance.leftHandXR.position.y < currentHeadY)
        {
            leftReach = Mathf.Clamp(currentHeadY - Instance.leftHandXR.position.y, 0.30f, 1.10f);
        }

        if (Instance.rightHandXR != null && Instance.rightHandXR.position.y < currentHeadY)
        {
            rightReach = Mathf.Clamp(currentHeadY - Instance.rightHandXR.position.y, 0.30f, 1.10f);
        }

        float symmetricReach = Mathf.Max(leftReach, rightReach);
        Instance.leftArmDownReach = symmetricReach;
        Instance.rightArmDownReach = symmetricReach;

        PlayerPrefs.SetFloat("Calib_HeadY", Instance.calibratedHeadHeight);
        PlayerPrefs.SetFloat("Calib_LeftDown", symmetricReach);
        PlayerPrefs.SetFloat("Calib_RightDown", symmetricReach);
        PlayerPrefs.Save();

        Debug.Log($"Cabeza: {currentHeadY:F2}m - Alcance Brazos: {symmetricReach:F2}m");
    }
    public static float GetCalibratedY(float percentage, bool isRightHand)
    {
        if (Instance == null) return -0.35f;

        float reach = isRightHand ? Instance.rightArmDownReach : Instance.leftArmDownReach;
        return -(reach * Mathf.Clamp01(percentage));
    }

    public static float GetCalibratedZ(float baseDistanceZ, bool isRightHand)
    {
        if (Instance == null) return baseDistanceZ;

        float reach = isRightHand ? Instance.rightArmDownReach : Instance.leftArmDownReach;
        float ratio = reach / Instance.defaultArmReachDown;
        return baseDistanceZ * ratio;
    }
    private void LoadCalibration()
    {
        calibratedHeadHeight = PlayerPrefs.GetFloat("Calib_HeadY", 1.65f);
        leftArmDownReach = PlayerPrefs.GetFloat("Calib_LeftDown", defaultArmReachDown);
        rightArmDownReach = PlayerPrefs.GetFloat("Calib_RightDown", defaultArmReachDown);
    }
    public static void SetUpGesture(Transform leftTransform, Transform rightTransform, Gesture gesture)
    {
        if (Instance == null) return;

        float leftLocalY = -(Instance.leftArmDownReach * gesture.LeftHandDistancePercentage);
        float rightLocalY = -(Instance.rightArmDownReach * gesture.RightHandDistancePercentage);

        float leftScaleRatio = Instance.leftArmDownReach / Instance.defaultArmReachDown;
        float rightScaleRatio = Instance.rightArmDownReach / Instance.defaultArmReachDown;

        if (leftTransform != null)
        {
            leftTransform.localPosition = new Vector3(
                -Instance.defaultSideOffset * leftScaleRatio,
                leftLocalY,
                Instance.defaultForwardOffset * leftScaleRatio
            );
        }

        if (rightTransform != null)
        {
            rightTransform.localPosition = new Vector3(
                Instance.defaultSideOffset * rightScaleRatio,
                rightLocalY,
                Instance.defaultForwardOffset * rightScaleRatio
            );
        }
    }
}