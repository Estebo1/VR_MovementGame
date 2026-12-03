using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Level1";

    [SerializeField] private Transform mainCameraTransform;
    [SerializeField] private Transform leftHandTransform;
    [SerializeField] private Transform rightHandTransform;

    [Header("VR Calibration Event")]
    public UnityEvent OnRecalibrateRequested;

    private VisualElement mainPanel;
    private VisualElement optionsPanel;
    private VisualElement recordsPanel;
    private VisualElement calibratingCountdownOverlay;
    private VisualElement recordsListContainer;
    private bool isCalibrating;

    private void Start()
    {
        if (PlayerData.Instance != null)
        {
            PlayerData.Instance.BindXRTransforms(mainCameraTransform, leftHandTransform, rightHandTransform);
        }
    }
    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        mainPanel = root.Q<VisualElement>("MainPanel");
        optionsPanel = root.Q<VisualElement>("OptionsPanel");
        recordsPanel = root.Q<VisualElement>("RecordsPanel");
        calibratingCountdownOverlay = root.Q<VisualElement>("CalibratingCountdownOverlay");
        recordsListContainer = root.Q<VisualElement>("RecordsListContainer");

        root.Q<Button>("BtnPlay").clicked += () => SceneManager.LoadScene(gameSceneName);
        root.Q<Button>("BtnOptions").clicked += () => ShowPanel(optionsPanel);
        root.Q<Button>("BtnExit").clicked += ExitGame;
        root.Q<Button>("BtnRecords").clicked += OpenRecordsPanel;

        root.Q<Button>("BtnRecalibrate").clicked += StartCalibrationSequence;

        root.Q<Button>("BtnBackFromOptions").clicked += () => ShowPanel(mainPanel);
        root.Q<Button>("BtnBackFromRecords").clicked += () => ShowPanel(mainPanel);
    }

    private void ShowPanel(VisualElement panelToShow)
    {
        mainPanel.style.display = DisplayStyle.None;
        optionsPanel.style.display = DisplayStyle.None;
        recordsPanel.style.display = DisplayStyle.None;

        if (calibratingCountdownOverlay != null)
            calibratingCountdownOverlay.style.display = DisplayStyle.None;

        panelToShow.style.display = DisplayStyle.Flex;
    }

    private void StartCalibrationSequence()
    {
        if (isCalibrating) return;
        StartCoroutine(CalibrationCountdownRoutine());
    }

    private IEnumerator CalibrationCountdownRoutine()
    {
        isCalibrating = true;

        if (calibratingCountdownOverlay != null)
            ShowPanel(calibratingCountdownOverlay);

        for (int i = 3; i > 0; i--)
        {
            yield return new WaitForSecondsRealtime(1f);
        }

        if (PlayerData.Instance != null)
        {
            PlayerData.SaveHandsPosition();
        }
        OnRecalibrateRequested?.Invoke();

        // 4. Regresar a OptionsPanel
        ShowPanel(optionsPanel);
        isCalibrating = false;
    }
    private void PopulateRecordsList()
    {
        recordsListContainer.Clear();
        List<RecordEntry> records = PlayerData.GetTopRecords();

        for (int i = 0; i < 10; i++)
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("record-row");

            Label nameLabel = new Label();
            nameLabel.AddToClassList("record-name");

            Label timeLabel = new Label();
            timeLabel.AddToClassList("record-time");

            if (i < records.Count)
            {
                nameLabel.text = $"{i + 1}. {records[i].playerName}";
                timeLabel.text = RecordsManager.FormatTime(records[i].timeSeconds);
            }
            else
            {
                nameLabel.text = $"{i + 1}. ---";
                timeLabel.text = "--:--.--";
            }

            row.Add(nameLabel);
            row.Add(timeLabel);
            recordsListContainer.Add(row);
        }
    }
    private void OpenRecordsPanel()
    {
        PopulateRecordsList();
        ShowPanel(recordsPanel);
    }

    private void ExitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}