using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;


public class GestureManager : MonoBehaviour
{

    [SerializeField] private Transform mainCameraTransform;
    [SerializeField] private Transform leftHandTransform;
    [SerializeField] private Transform rightHandTransform;

    [SerializeField] private Gesture startingGesture;
    [SerializeField] private Gesture[] gestures;
    [SerializeField] private float cooldownGestures;
    [SerializeField] private GameHUDController gameHUDController;
    [SerializeField] private bool startWithBoostCharged = false;

    private bool hasBoostCharge = false;
    public bool HasBoostCharge => hasBoostCharge;
    private enum EGestureState
    {
        Idle,
        StartingGesture,
        WaitingForStartingGesture,
        Casting,
        Cooldown,
    }
    private EGestureState currentState = EGestureState.Idle;

    private bool isCasting;
    private bool hasCastedStartingGesture = false;
    private bool hasCastedGesture = false;
    public bool IsCasting => isCasting;
    public bool IsTutorialMode { get; set; }
    private void Awake()
    {
        if (PlayerData.Instance != null)
        {
            PlayerData.Instance.BindXRTransforms(mainCameraTransform, leftHandTransform, rightHandTransform);
        }
    }
    void Start()
    {
        startingGesture.Cast.AddListener(IsStartingGestureCasted);

        foreach (Gesture gesture in gestures)
        {
            gesture.Cast.AddListener(IsGestureCasted);
        }

        hasBoostCharge = startWithBoostCharged;
        if (gameHUDController != null)
            gameHUDController.SetBoostAvailable(hasBoostCharge);
    }
    public void GrantBoostCharge()
    {
        hasBoostCharge = true;
        if (gameHUDController != null)
        {
            gameHUDController.SetBoostAvailable(true);
        }
        Debug.Log("¡Boost cargado! Icono encendido.");
    }
    public void ApplyCalibrationToGestures()
    {
        if (startingGesture != null)
            startingGesture.RecalculateColliders();

        if (gestures != null)
        {
            foreach (Gesture gesture in gestures)
            {
                if (gesture != null)
                    gesture.RecalculateColliders();
            }
        }
        Physics.SyncTransforms();
    }
    void Update()
    {
        if (IsTutorialMode) return;
        switch (currentState)
        {
            case EGestureState.Idle:
                IdleState();
                break;
            case EGestureState.StartingGesture:
                StartingGesture();
                break;
            case EGestureState.WaitingForStartingGesture:
                WaitForStartingGestureToComplete();
                break;
            case EGestureState.Casting:
                Casting();
                break;
            case EGestureState.Cooldown:
                Cooldown();
                break;
        }
    }

    #region States
    void IdleState()
    {
        if (hasBoostCharge && IsRTPressed() && IsLTPressed())
        {
            currentState = EGestureState.StartingGesture;
            Debug.LogWarning("Pressed Start");
        }
        else
        {
            if (!isCasting) return;

            startingGesture.StopCasting();
            foreach (Gesture gesture in gestures)
            {
                gesture.StopCasting();
            }
            hasCastedGesture = false;
            hasCastedStartingGesture = false;
            isCasting = false;
        }
    }
    void StartingGesture()
    {
        startingGesture.StartCasting();
        currentState = EGestureState.WaitingForStartingGesture;
    }
    void WaitForStartingGestureToComplete()
    {
        if (hasCastedStartingGesture)
        {
            currentState = EGestureState.Casting;
        }
        else if (!IsRTPressed() || !IsLTPressed())
        {
            startingGesture.StopCasting();
            currentState = EGestureState.Idle;
        }
    }
    void Casting()
    {
        if (hasCastedGesture)
        {
            foreach (Gesture gesture in gestures)
            {
                gesture.StopCasting();
            }
            currentState = EGestureState.Cooldown;
            return;
        }
        if (!IsRTPressed() || !IsLTPressed())
        {
            startingGesture.StopCasting();
            currentState = EGestureState.Idle;
        }

        if (isCasting) return;

        foreach (Gesture gesture in gestures)
        {
            gesture.StartCasting();
        }
        isCasting = true;
    }

    float cooldownTimer = 0f;
    public void Cooldown()
    {
        cooldownTimer += Time.deltaTime;
        if (cooldownTimer >= cooldownGestures)
        {
            cooldownTimer = 0f;
            startingGesture.StopCasting();
            hasCastedStartingGesture = false;
            hasCastedGesture = false;
            isCasting = false;
            currentState = EGestureState.Idle;
        }
    }

    #endregion
    #region Input
    public bool IsRTPressed()
    {
        InputDevice rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if (rightHand.TryGetFeatureValue(CommonUsages.trigger, out float triggerValue))
        {
            return triggerValue > 0.5f;
        }
        return false;
    }
    public bool IsLTPressed()
    {
        InputDevice leftHand = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        if (leftHand.TryGetFeatureValue(CommonUsages.trigger, out float triggerValue))
        {
            return triggerValue > 0.5f;
        }
        return false;
    }
    #endregion
    public void IsStartingGestureCasted()
    {
        hasCastedStartingGesture = true;
        Debug.LogWarning("StartCasting");
    }
    public void IsGestureCasted()
    {
        hasCastedGesture = true;
        hasBoostCharge = false;

        if (gameHUDController != null)
        {
            gameHUDController.SetBoostAvailable(false);
        }
    }
}
 