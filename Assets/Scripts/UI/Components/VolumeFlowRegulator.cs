using UnityEngine;
using UnityEngine.UIElements;
using Component = BlueTea.UIFramework.Component;

[UxmlElement]
public partial class VolumeFlowRegulator : Component
{
    private readonly OverviewModeManager overviewModeManager;
    public Button VolumeFlowUpButton;
    public Button VolumeFlowDownButton;
    public Label ValueLabel;
    private readonly HeatingSystem heatingSystem;

    public VolumeFlowRegulator()
    {
        overviewModeManager = Object.FindAnyObjectByType<OverviewModeManager>();
        heatingSystem = Object.FindAnyObjectByType<HeatingSystem>();

        if (overviewModeManager != null)
            overviewModeManager.OnEnterInspectionMode += OnEnterInspectionMode;

        VolumeFlowUpButton.clicked += PositiveButtonOnClicked_Handler;

        VolumeFlowDownButton.clicked += NegativeButtonOnClicked_Handler;

        if (heatingSystem != null)
            heatingSystem.RoomTemperaturesRecalculated += SetLabel;

        RegisterCallback<AttachToPanelEvent>(AttachFromPanelEvent_Handler);
    }

    private void SetLabel()
    {
        if (ValueLabel == null || overviewModeManager.CurrentInspectedRadiator == null)
            return;

        int value = Mathf.RoundToInt(overviewModeManager.CurrentInspectedRadiator.VolumeFlow * heatingSystem.VolumeFlowMaximumValue);
        ValueLabel.text = value.ToString();
    }

    private void OnEnterInspectionMode(InspectableObject inspectableObject)
    {
        SetLabel();
    }

    private void AttachFromPanelEvent_Handler(AttachToPanelEvent attachToPanelEvent)
    {
        RegisterCallback<DetachFromPanelEvent>(DetachFromPanelEvent_Handler);
    }

    private void DetachFromPanelEvent_Handler(DetachFromPanelEvent detachFromPanelEvent)
    {
        if (overviewModeManager != null)
            overviewModeManager.OnEnterInspectionMode -= OnEnterInspectionMode;

        if (VolumeFlowUpButton != null)
            VolumeFlowUpButton.clicked -= PositiveButtonOnClicked_Handler;

        if (VolumeFlowDownButton != null)
            VolumeFlowDownButton.clicked -= NegativeButtonOnClicked_Handler;

        if (heatingSystem != null)
            heatingSystem.RoomTemperaturesRecalculated -= SetLabel;
    }

    private void NegativeButtonOnClicked_Handler()
    {
        if (overviewModeManager.CurrentInspectedRadiator != null)
            overviewModeManager.CurrentInspectedRadiator.VolumeFlow -= heatingSystem.VolumeFlowIncrement;

        if (heatingSystem != null)
            heatingSystem.PlayDecreaseVolumeFlow();

        SetLabel();
    }

    private void PositiveButtonOnClicked_Handler()
    {
        if (overviewModeManager.CurrentInspectedRadiator != null)
            overviewModeManager.CurrentInspectedRadiator.VolumeFlow += heatingSystem.VolumeFlowIncrement;

        if (heatingSystem != null)
            heatingSystem.PlayIncreaseVolumeFlow();

        SetLabel();
    }
}
