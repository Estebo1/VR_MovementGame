using UnityEngine;
using UnityEngine.UIElements;

public class GameHUDController : MonoBehaviour
{
    [SerializeField] private RunScript runScript;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform finishLine;

    private VisualElement progressFill;
    private VisualElement boostReadyIcon;
    private Label speedValueLabel;
    private float totalRaceDistance;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        progressFill = root.Q<VisualElement>("ProgressFill");
        boostReadyIcon = root.Q<VisualElement>("BoostReadyIcon");
        speedValueLabel = root.Q<Label>("SpeedValueLabel");

        if (startPoint != null && finishLine != null)
        {
            totalRaceDistance = Vector3.Distance(startPoint.position, finishLine.position);
        }
    }

    private void Update()
    {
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
        if (playerTransform == null || finishLine == null || totalRaceDistance <= 0.01f) return;

        float remainingDistance = Vector3.Distance(playerTransform.position, finishLine.position);
        float progress = Mathf.Clamp01(1f - (remainingDistance / totalRaceDistance));

        progressFill.style.width = Length.Percent(progress * 100f);
    }

    public void SetBoostAvailable(bool isAvailable)
    {
        if (boostReadyIcon == null) return;

        boostReadyIcon.style.display = isAvailable ? DisplayStyle.Flex : DisplayStyle.None;
    }
}