using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Level1";

    [Header("VR Calibration Event")]
    public UnityEvent OnRecalibrateRequested;

    private VisualElement mainPanel;
    private VisualElement optionsPanel;
    private VisualElement recordsPanel;
    private VisualElement recordsListContainer;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        mainPanel = root.Q<VisualElement>("MainPanel");
        optionsPanel = root.Q<VisualElement>("OptionsPanel");
        recordsPanel = root.Q<VisualElement>("RecordsPanel");
        recordsListContainer = root.Q<VisualElement>("RecordsListContainer");

        root.Q<Button>("BtnPlay").clicked += () => SceneManager.LoadScene(gameSceneName);
        root.Q<Button>("BtnOptions").clicked += () => ShowPanel(optionsPanel);
        root.Q<Button>("BtnExit").clicked += ExitGame;
        root.Q<Button>("BtnRecords").clicked += OpenRecordsPanel;

        root.Q<Button>("BtnRecalibrate").clicked += RecalibratePlayerSize;
        root.Q<Button>("BtnBackFromOptions").clicked += () => ShowPanel(mainPanel);

        root.Q<Button>("BtnBackFromRecords").clicked += () => ShowPanel(mainPanel);
    }

    private void ShowPanel(VisualElement panelToShow)
    {
        mainPanel.style.display = DisplayStyle.None;
        optionsPanel.style.display = DisplayStyle.None;
        recordsPanel.style.display = DisplayStyle.None;

        panelToShow.style.display = DisplayStyle.Flex;
    }

    private void RecalibratePlayerSize()
    {
        Debug.Log("Recalculando altura de jugador");
        OnRecalibrateRequested?.Invoke();
    }

    private void OpenRecordsPanel()
    {
        PopulateRecordsList();
        ShowPanel(recordsPanel);
    }

    private void PopulateRecordsList()
    {
        recordsListContainer.Clear();
        List<RecordEntry> records = RecordsManager.GetRecords();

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

    private void ExitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}