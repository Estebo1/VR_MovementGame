using System.Collections;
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

    [Header("Records")]
    [SerializeField] private string defaultRunnerName = "Runner";

    private Label timerValueLabel;
    private float elapsedRaceTime = 0f;
    private bool isRaceFinished = false;

    private float[] segmentDistances;
    private float totalTrackLength;
    private int currentSegment = 0;
    private bool isPaused = false;

    private VisualElement progressFill;
    private VisualElement boostReadyIcon;
    private VisualElement pauseOverlay;
    private VisualElement recalibrateOverlay;
    private VisualElement calibratingCountdownOverlay;
    private Label speedValueLabel;
    private Label countdownNumberLabel;
    private bool isCalibrating;


    private Transform originalParent;
    private Vector3 originalLocalPos;
    private Quaternion originalLocalRot;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        progressFill = root.Q<VisualElement>("ProgressFill");
        boostReadyIcon = root.Q<VisualElement>("BoostReadyIcon");
        pauseOverlay = root.Q<VisualElement>("PauseOverlay");
        recalibrateOverlay = root.Q<VisualElement>("RecalibrateOverlay");
        calibratingCountdownOverlay = root.Q<VisualElement>("CalibratingCountdownOverlay");
        speedValueLabel = root.Q<Label>("SpeedValueLabel");

        Button btnResume = root.Q<Button>("BtnResume");
        Button btnOpenRecalibration = root.Q<Button>("BtnOpenRecalibrate");
        Button btnExit = root.Q<Button>("BtnExitToMenu");

        Button btnRecalibrate = root.Q<Button>("BtnCalibrateHeight");
        Button btnBackFromRecalibrate = root.Q<Button>("BtnBackFromRecalibrate");

        if (btnResume != null) btnResume.clicked += () => SetPauseState(false);
        if (btnOpenRecalibration != null) btnOpenRecalibration.clicked += OpenRecalibrateMenu;
        if (btnExit != null) btnExit.clicked += ExitToMainMenu;

        root.Q<Button>("BtnCalibrateHeight").clicked += StartCalibrationSequence;
        root.Q<Button>("BtnBackFromRecalibrate").clicked += BackToPauseMenu;

        if (pauseInput.action != null)
        {
            pauseInput.action.performed += OnPauseButtonPressed;
            pauseInput.action.Enable();
        }
        timerValueLabel = root.Q<Label>("TimerValueLabel");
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
        // Guarda su posición original pegada a la Main Camera
        originalParent = transform.parent;
        originalLocalPos = transform.localPosition;
        originalLocalRot = transform.localRotation;

        CalculateTrackLength();
    }
    private void Update()
    {
        if (isPaused)
        {
            Physics.SyncTransforms();
            return;
        }
        UpdateRaceTimer();
        UpdateSpeedometer();
        UpdateRaceProgress();
    }
    private void UpdateRaceTimer()
    {
        if (isRaceFinished) return;
        elapsedRaceTime += Time.deltaTime;
        if (timerValueLabel != null)
        {
            timerValueLabel.text = RecordsManager.FormatTime(elapsedRaceTime);
        }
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
        if (isCalibrating) return;
        SetPauseState(!isPaused);
    }
    public void SetPauseState(bool pause)
    {
        isPaused = pause;

        if (isPaused)
        {
            transform.SetParent(null, true);

            pauseOverlay.style.display = DisplayStyle.Flex;
            recalibrateOverlay.style.display = DisplayStyle.None;
            if (calibratingCountdownOverlay != null)
                calibratingCountdownOverlay.style.display = DisplayStyle.None;

            Time.timeScale = 0f;
        }
        else
        {
            if (originalParent != null)
            {
                transform.SetParent(originalParent, false);
                transform.localPosition = originalLocalPos;
                transform.localRotation = originalLocalRot;
            }
            pauseOverlay.style.display = DisplayStyle.None;
            recalibrateOverlay.style.display = DisplayStyle.None;
            if (calibratingCountdownOverlay != null)
                calibratingCountdownOverlay.style.display = DisplayStyle.None;

            Time.timeScale = 1f;
        }
    }
    private void OpenRecalibrateMenu()
    {
        pauseOverlay.style.display = DisplayStyle.None;
        recalibrateOverlay.style.display = DisplayStyle.Flex;
    }
    private void StartCalibrationSequence()
    {
        if (isCalibrating) return;
        StartCoroutine(CalibrationCountdownRoutine());
    }
    private IEnumerator CalibrationCountdownRoutine()
    {
        isCalibrating = true;

        // 1. Ocultar menú de calibrar y mostrar pantalla "CALIBRATING... DON'T MOVE"
        recalibrateOverlay.style.display = DisplayStyle.None;
        if (calibratingCountdownOverlay != null)
            calibratingCountdownOverlay.style.display = DisplayStyle.Flex;

        // 2. Cuenta regresiva de 3 segundos en tiempo real (ignora Time.timeScale = 0)
        for (int i = 3; i > 0; i--)
        {
            if (countdownNumberLabel != null)
                countdownNumberLabel.text = i.ToString();

            yield return new WaitForSecondsRealtime(1f);
        }

        if (PlayerData.Instance != null)
        {
            PlayerData.SaveHandsPosition();
        }
        OnRecalibrateRequested?.Invoke();

        if (calibratingCountdownOverlay != null)
            calibratingCountdownOverlay.style.display = DisplayStyle.None;

        pauseOverlay.style.display = DisplayStyle.Flex;
        isCalibrating = false;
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