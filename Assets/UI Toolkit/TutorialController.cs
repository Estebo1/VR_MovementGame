using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using UnityEngine.XR;

public class TutorialController : MonoBehaviour
{
    public enum ETutorialStep
    {
        MoveHands = 0,
        HoldTriggers = 1,
        StartingGesture = 2,
        BoostGesture = 3,
        Completed = 4
    }

    [Header("Referencias de Gestos y Manos")]
    [SerializeField] private GestureManager gestureManager;
    [SerializeField] private Gesture startingGesture;
    [SerializeField] private Gesture boostGesture;
    [SerializeField] private Transform leftHandTransform;
    [SerializeField] private Transform rightHandTransform;
    [SerializeField] private GameHUDController gameHUDController;

    [Header("Imágenes de cada Slide (Sprites o Texture2D)")]
    [SerializeField] private Texture2D slide1MoveHandsImg;
    [SerializeField] private Texture2D slide2HoldTriggersImg;
    [SerializeField] private Texture2D slide3StartingPoseImg;
    [SerializeField] private Texture2D slide4BoostPushImg;

    [Header("Textos de instrucciones")]
    [SerializeField] private string slide1Text = "SWING YOUR HANDS TO RUN";
    [SerializeField] private string slide2Text = "HOLD BOTH TRIGGERS";
    [SerializeField] private string slide3Text = "PLACE HANDS AT YOUR HIPS";
    [SerializeField] private string slide4Text = "PUSH FORWARD TO BOOST!";

    [Header("Ajuste de deteccion de movimiento de manos")]
    [SerializeField] private float requiredHandMovementDistance = 0.8f;
    [SerializeField] private float initialSettleDelay = 0.5f;   
    [SerializeField] private float requiredSwingTime = 2.0f;    
    [SerializeField] private float minSwingSpeed = 0.35f;
    [SerializeField] private float minHandDeltaPerFrame = 0.008f;

    private float step1Timer = 0f;
    private float accumulatedSwingTime = 0f;
    private bool hasInitializedHandPositions = false;

    [Header("Eventos de Carrera")]
    public UnityEvent OnTutorialCompletedWithBoost;
    public UnityEvent<bool> OnTutorialActiveChanged;
    private VisualElement tutorialOverlay;
    private Label stepIndicatorLabel;
    private Label instructionLabel;
    private VisualElement poseImageElement;

    private ETutorialStep currentStep = ETutorialStep.MoveHands;
    private bool isTutorialActive = false;
    private float accumulatedHandMovement = 0f;
    private Vector3 lastLeftLocalPos;
    private Vector3 lastRightLocalPos;

    public bool IsTutorialActive => isTutorialActive;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        tutorialOverlay = root.Q<VisualElement>("TutorialOverlay");
        stepIndicatorLabel = root.Q<Label>("TutorialStepIndicator");
        instructionLabel = root.Q<Label>("TutorialInstructionLabel");
        poseImageElement = root.Q<VisualElement>("TutorialPoseImage");

        if (startingGesture != null)
            startingGesture.Cast.AddListener(HandleStartingGestureCompleted);

        if (boostGesture != null)
            boostGesture.Cast.AddListener(HandleBoostGestureCompleted);
    }

    private void OnDisable()
    {
        if (startingGesture != null)
            startingGesture.Cast.RemoveListener(HandleStartingGestureCompleted);

        if (boostGesture != null)
            boostGesture.Cast.RemoveListener(HandleBoostGestureCompleted);
    }

    private void Start()
    {
        StartTutorial();
    }

    public void StartTutorial()
    {
        isTutorialActive = true;
        Time.timeScale = 1f;
        if (gestureManager != null) gestureManager.IsTutorialMode = true;
        OnTutorialActiveChanged?.Invoke(true);
        step1Timer = 0f;
        accumulatedSwingTime = 0f;
        hasInitializedHandPositions = false;

        if (tutorialOverlay != null)
            tutorialOverlay.style.display = DisplayStyle.Flex;

        SetStep(ETutorialStep.MoveHands);
    }
    private void FinishTutorial()
    {
        isTutorialActive = false;

        if (tutorialOverlay != null)
            tutorialOverlay.style.display = DisplayStyle.None;

        if (gestureManager != null)
            gestureManager.IsTutorialMode = false;

        OnTutorialActiveChanged?.Invoke(false);
        OnTutorialCompletedWithBoost?.Invoke();
    }
    private void Update()
    {
        if (!isTutorialActive) return;

        if (gameHUDController != null && gameHUDController.IsPaused) return;
        Physics.SyncTransforms();

        switch (currentStep)
        {
            case ETutorialStep.MoveHands:
                UpdateMoveHandsStep();
                break;
            case ETutorialStep.HoldTriggers:
                UpdateHoldTriggersStep();
                break;
            case ETutorialStep.StartingGesture:
                if (!AreBothTriggersHeld())
                {
                    if (startingGesture != null) startingGesture.StopCasting();
                    SetStep(ETutorialStep.HoldTriggers);
                }
                break;
            case ETutorialStep.BoostGesture:
                if (!AreBothTriggersHeld())
                {
                    if (boostGesture != null) boostGesture.StopCasting();
                    SetStep(ETutorialStep.HoldTriggers);
                }
                break;
        }
    }
    public void SetTutorialOverlayVisible(bool visible)
    {
        if (!isTutorialActive || tutorialOverlay == null) return;
        tutorialOverlay.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
    }
    private void UpdateMoveHandsStep()
    {
        if (leftHandTransform == null || rightHandTransform == null) return;

        step1Timer += Time.deltaTime;
        if (step1Timer < initialSettleDelay)
        {
            lastLeftLocalPos = leftHandTransform.localPosition;
            lastRightLocalPos = rightHandTransform.localPosition;
            return;
        }

        if (!hasInitializedHandPositions)
        {
            lastLeftLocalPos = leftHandTransform.localPosition;
            lastRightLocalPos = rightHandTransform.localPosition;
            hasInitializedHandPositions = true;
            return;
        }

        float leftDelta = Vector3.Distance(leftHandTransform.localPosition, lastLeftLocalPos);
        float rightDelta = Vector3.Distance(rightHandTransform.localPosition, lastRightLocalPos);

        lastLeftLocalPos = leftHandTransform.localPosition;
        lastRightLocalPos = rightHandTransform.localPosition;

        if (leftDelta > minHandDeltaPerFrame || rightDelta > minHandDeltaPerFrame)
        {
            accumulatedSwingTime += Time.deltaTime;
        }

        if (accumulatedSwingTime >= requiredSwingTime)
        {
            SetStep(ETutorialStep.HoldTriggers);
        }
    }

    private void UpdateHoldTriggersStep()
    {
        if (AreBothTriggersHeld())
        {
            SetStep(ETutorialStep.StartingGesture);
        }
    }

    private void SetStep(ETutorialStep newStep)
    {
        currentStep = newStep;

        switch (currentStep)
        {
            case ETutorialStep.MoveHands:
                UpdateSlideUI(1, slide1Text, slide1MoveHandsImg);
                break;

            case ETutorialStep.HoldTriggers:
                UpdateSlideUI(2, slide2Text, slide2HoldTriggersImg);
                break;

            case ETutorialStep.StartingGesture:
                UpdateSlideUI(3, slide3Text, slide3StartingPoseImg);
                if (startingGesture != null)
                {
                    startingGesture.StopCasting();
                    startingGesture.StartCasting();
                }
                break;

            case ETutorialStep.BoostGesture:
                UpdateSlideUI(4, slide4Text, slide4BoostPushImg);
                if (boostGesture != null)
                {
                    boostGesture.StopCasting();
                    boostGesture.StartCasting();
                }
                break;

            case ETutorialStep.Completed:
                FinishTutorial();
                break;
        }
    }

    private void UpdateSlideUI(int stepNumber, string instruction, Texture2D poseTexture)
    {
        if (stepIndicatorLabel != null)
            stepIndicatorLabel.text = $"STEP {stepNumber} / 4";

        if (instructionLabel != null)
            instructionLabel.text = instruction;

        if (poseImageElement != null)
        {
            poseImageElement.style.backgroundImage = poseTexture != null
                ? new StyleBackground(poseTexture)
                : StyleKeyword.None;
        }
    }

    private void HandleStartingGestureCompleted()
    {
        if (!isTutorialActive || currentStep != ETutorialStep.StartingGesture) return;

        if (AreBothTriggersHeld())
        {
            SetStep(ETutorialStep.BoostGesture);
        }
        else
        {
            SetStep(ETutorialStep.HoldTriggers);
        }
    }

    private void HandleBoostGestureCompleted()
    {
        if (!isTutorialActive || currentStep != ETutorialStep.BoostGesture) return;
        if (AreBothTriggersHeld())
        {
            SetStep(ETutorialStep.Completed);
        }
        else
        {
            SetStep(ETutorialStep.HoldTriggers);
        }
    }
    
    private bool AreBothTriggersHeld()
    {
        if (gestureManager != null)
            return gestureManager.IsRTPressed() && gestureManager.IsLTPressed();
        InputDevice rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        InputDevice leftHand = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        bool rt = rightHand.TryGetFeatureValue(CommonUsages.trigger, out float rVal) && rVal > 0.5f;
        bool lt = leftHand.TryGetFeatureValue(CommonUsages.trigger, out float lVal) && lVal > 0.5f;
        return rt && lt;
    }
}