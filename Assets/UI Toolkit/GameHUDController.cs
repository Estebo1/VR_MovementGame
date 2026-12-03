using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameHUDController : MonoBehaviour
{
    [Header("HUD References")]
    [SerializeField] private RunScript runScript;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform[] trackPoints;
    [SerializeField] private float checkpointReachRadius = 8f;

    [Header("Pause Menu Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private InputActionProperty pauseInput;
    public UnityEvent OnRecalibrateRequested;

    private float[] segmentDistances;
    private float totalTrackLength;
    private int currentSegment = 0;
    private bool isPaused = false;

    private VisualElement progressFill;
    private VisualElement boostReadyIcon;
    private VisualElement pauseOverlay;
    private VisualElement recalibrateOverlay;
    private Label speedValueLabel;

    private void Awake()
    {
        // Si no asignaste ninguna acción en el Inspector, crea bindings universales para South / A
        if (pauseInput.action == null)
        {
            var action = new InputAction(name: "TogglePause", type: InputActionType.Button);

            action.AddBinding("<XRController>{RightHand}/primaryButton");
            action.AddBinding("<OculusTouchController>{RightHand}/primaryButton");
            action.AddBinding("<XRController>/primaryButton");
            action.AddBinding("<Keyboard>/escape");

            pauseInput = new InputActionProperty(action);
        }
    }

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        progressFill = root.Q<VisualElement>("ProgressFill");
        boostReadyIcon = root.Q<VisualElement>("BoostReadyIcon");
        pauseOverlay = root.Q<VisualElement>("PauseOverlay");
        recalibrateOverlay = root.Q<VisualElement>("RecalibrateOverlay");
        speedValueLabel = root.Q<Label>("SpeedValueLabel");

        Button btnResume = root.Q<Button>("BtnResume");
        Button btnOpenRecalibration = root.Q<Button>("BtnOpenRecalibrate");
        Button btnExit = root.Q<Button>("BtnExitToMenu");

        Button btnRecalibrate = root.Q<Button>("BtnCalibrateHeight");
        Button btnBackFromRecalibrate = root.Q<Button>("BtnBackFromRecalibrate");

        if (btnResume != null) btnResume.clicked += () => SetPauseState(false);
        if (btnOpenRecalibration != null) btnOpenRecalibration.clicked += OpenRecalibrateMenu;
        if (btnExit != null) btnExit.clicked += ExitToMainMenu;

        if (btnRecalibrate != null) btnRecalibrate.clicked += RecalibratePlayer;
        if (btnBackFromRecalibrate != null) btnBackFromRecalibrate.clicked += BackToPauseMenu;

        if (pauseInput.action != null)
        {
            pauseInput.action.performed += OnPauseButtonPressed;
            pauseInput.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (pauseInput.action != null)
        {
            pauseInput.action.performed -= OnPauseButtonPressed;
            pauseInput.action.Disable();
        }
        Time.timeScale = 1f;
    }
    private void Start()
    {
        CalculateTrackLength();
    }
    private void Update()
    {
        if (isPaused) return;
        UpdateSpeedometer();
        UpdateRaceProgress();
    }

    private void UpdateSpeedometer()
    {
        if (runScript == null || speedValueLabel == null) return;

        speedValueLabel.text = runScript.CurrentSpeed.ToString("F1");
    }

    private void UpdateRaceProgress()
    {
        if (playerTransform == null || trackPoints == null || trackPoints.Length < 2 || totalTrackLength <= 0.01f)
            return;
        //Llego o completo la carrera
        if (currentSegment >= trackPoints.Length - 1)
        {
            progressFill.style.width = Length.Percent(100f);
            return;
        }

        //Checa si ya llego al siguiente checkpoint
        float distToNextPoint = Vector3.Distance(playerTransform.position, trackPoints[currentSegment + 1].position);
        if (distToNextPoint <= checkpointReachRadius)
        {
            currentSegment++;
            if (currentSegment >= trackPoints.Length - 1)
            {
                progressFill.style.width = Length.Percent(100f);
                //Completo la carrera
                return;
            }
        }

        float distanceCovered = 0f;
        for (int i = 0; i < currentSegment; i++)
        {
            distanceCovered += segmentDistances[i];
        }

        Vector3 segStart = trackPoints[currentSegment].position;
        Vector3 segEnd = trackPoints[currentSegment + 1].position;
        Vector3 segDir = (segEnd - segStart).normalized;
        float proj = Vector3.Dot(playerTransform.position - segStart, segDir);
        distanceCovered += Mathf.Clamp(proj, 0f, segmentDistances[currentSegment]);
        float progress = Mathf.Clamp01(distanceCovered / totalTrackLength);
        progressFill.style.width = Length.Percent(progress * 100f);
    }
    private void CalculateTrackLength()
    {
        if (trackPoints == null || trackPoints.Length < 2) return;

        segmentDistances = new float[trackPoints.Length - 1];
        totalTrackLength = 0f;

        for (int i = 0; i < trackPoints.Length - 1; i++)
        {
            float dist = Vector3.Distance(trackPoints[i].position, trackPoints[i + 1].position);
            segmentDistances[i] = dist;
            totalTrackLength += dist;
        }
    }
    private void OnDrawGizmos()
    {
        if (trackPoints == null || trackPoints.Length < 2) return;

        Gizmos.color = Color.cyan;
        for (int i = 0; i < trackPoints.Length - 1; i++)
        {
            if (trackPoints[i] != null && trackPoints[i + 1] != null)
            {
                Gizmos.DrawLine(trackPoints[i].position, trackPoints[i + 1].position);
                Gizmos.DrawWireSphere(trackPoints[i].position, checkpointReachRadius);
            }
        }
    }
    private void OnPauseButtonPressed(InputAction.CallbackContext ctx)
    {
        SetPauseState(!isPaused);
    }
    public void SetPauseState(bool pause)
    {
        isPaused = pause;

        if (pauseOverlay != null)
        {
            pauseOverlay.style.display = isPaused ? DisplayStyle.Flex : DisplayStyle.None;
        }

        Time.timeScale = isPaused ? 0f : 1f;
    }
    private void OpenRecalibrateMenu()
    {
        pauseOverlay.style.display = DisplayStyle.None;
        recalibrateOverlay.style.display = DisplayStyle.Flex;
    }

    private void BackToPauseMenu()
    {
        recalibrateOverlay.style.display = DisplayStyle.None;
        pauseOverlay.style.display = DisplayStyle.Flex;
    }
    private void RecalibratePlayer()
    {
        Debug.Log("Recalibrando altura/alcance desde pausa...");
        OnRecalibrateRequested?.Invoke();
    }
    private void ExitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
    public void SetBoostAvailable(bool isAvailable)
    {
        if (boostReadyIcon == null) return;

        boostReadyIcon.style.display = isAvailable ? DisplayStyle.Flex : DisplayStyle.None;
    }
}