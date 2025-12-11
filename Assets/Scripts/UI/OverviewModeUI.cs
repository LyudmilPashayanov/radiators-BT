using System.Linq;
using System.Text.RegularExpressions;
using BlueTea.Core.Api;
using BlueTea.Core.Audio;
using BlueTea.UIFramework;
using BlueTea.UIFramework.Extensions;
using UnityEngine;
using UnityEngine.UIElements;
using Component = BlueTea.UIFramework.Component;

[UxmlElement]
public partial class OverviewModeUI : Component
{
    public bool IsShowingTemperatureLabelEnabled;

    private OverviewModeManager overviewModeManager;
    private FloorManager floorManager;

    public VisualElement OverviewModeDivider1;
    public VisualElement OverviewModeDivider2;
    public VisualElement OverviewModeDivider3;

    public Button ToggleOverviewModeButton;
    public VisualElement CurrentRoomContainer;
    public VisualElement FloorSwitchContainer;
    public VisualElement RoomNavigationContainer;
    public Button ExitOverviewModeButton;
    public Label ToggleOverviewModeLabel;
    public VolumeFlowRegulator VolumeFlowRegulator;

    public Button FloorUpButton;
    public Button FloorDownButton;

    private AudioClip floorSwitchSound;

    protected override void Initialize()
    {
        base.Initialize();

        pickingMode = PickingMode.Ignore;
        if (OverviewModeDivider1 != null && OverviewModeDivider2 != null)
        {
            OverviewModeDivider1.pickingMode = PickingMode.Ignore;
            OverviewModeDivider2.pickingMode = PickingMode.Ignore;
            OverviewModeDivider3.pickingMode = PickingMode.Ignore;
        }

        floorSwitchSound = Resources.Load<AudioClip>("Sounds/Short-Wooden-Tick-Sound-mp3");

        overviewModeManager = Object.FindObjectsByType<OverviewModeManager>(FindObjectsInactive.Include, FindObjectsSortMode.None).First();
        floorManager = Object.FindObjectsByType<FloorManager>(FindObjectsInactive.Include, FindObjectsSortMode.None).First();

        if (floorManager == null || overviewModeManager == null)
        {
            Debug.LogError("Setup of the Overview mode was not correct. Please check if the Overview mode manager, the floor manager and the root element of the UI are available.");
            return;
        }

        RegisterOverviewModeEvents();
        RegisterRoomInspectionButtons();

        SetupButtons();
        SetupFloorSwitch();

        RegisterOnInspectionModeEvents();
        RegisterLessonEndEvent();
    }

    private void RegisterLessonEndEvent()
    {
        LevelService.Instance.LevelSessionEnded += LessonServiceOnLessonFinished_Handler;
    }

    private void RegisterOverviewModeEvents()
    {
        if (overviewModeManager == null)
            return;

        overviewModeManager.OnEnterOverviewModeAction += OnEnterOverviewMode;
        overviewModeManager.OnExitOverviewModeAction += OnExitOverviewMode;
        SetOverviewModeUIEnabled(false);
    }

    private void RegisterOnInspectionModeEvents()
    {
        if (overviewModeManager == null)
            return;

        overviewModeManager.OnEnterInspectionMode += UpdateCurrentRoomLabel;
        overviewModeManager.OnEnterInspectionMode += OnEnterInspectionMode;
        SetInspectionModeUIEnabled(false);
    }

    private void UnregisterLessonEndEvent()
    {
        LevelService.Instance.LevelSessionEnded -= LessonServiceOnLessonFinished_Handler;
    }

    private void UnregisterOnInspectionModeEvents()
    {
        if (overviewModeManager == null)
            return;

        overviewModeManager.OnEnterInspectionMode -= UpdateCurrentRoomLabel;
        overviewModeManager.OnEnterInspectionMode -= OnEnterInspectionMode;
    }

    private void UnregisterOverviewModeEvents()
    {
        if (overviewModeManager == null)
            return;

        overviewModeManager.OnEnterOverviewModeAction -= OnEnterOverviewMode;
        overviewModeManager.OnExitOverviewModeAction -= OnExitOverviewMode;
    }

    protected override void Destroy()
    {
        base.Destroy();
        UnregisterOnInspectionModeEvents();
        UnregisterOverviewModeEvents();
        UnregisterLessonEndEvent();

        if (ToggleOverviewModeButton != null && overviewModeManager != null)
            ToggleOverviewModeButton.clicked -= overviewModeManager.ToggleBetweenOverviewModeAndFirstPersonControllerCamera;

        if (ExitOverviewModeButton != null)
            ExitOverviewModeButton.clicked -= OnExitOverviewModeButtonClicked;
    }

    private void OnEnterOverviewMode()
    {
        SetInspectionModeUIEnabled(false);
        SetOverviewModeUIEnabled(true);

        foreach (TemperatureLabel temperatureLabel in Object.FindObjectsByType<TemperatureLabel>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            temperatureLabel.gameObject.SetActive(IsShowingTemperatureLabelEnabled);
        }

        if (ToggleOverviewModeLabel != null)
            ToggleOverviewModeLabel.text = LocalizationManager.Instance.GetLocalizedString("ui", "exit_button");
    }

    private void OnExitOverviewMode()
    {
        SetOverviewModeUIEnabled(false);

        foreach (TemperatureLabel temperatureLabel in Object.FindObjectsByType<TemperatureLabel>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID))
        {
            temperatureLabel.gameObject.SetActive(false);
        }

        if (ToggleOverviewModeLabel != null)
            ToggleOverviewModeLabel.text = LocalizationManager.Instance.GetLocalizedString("ui", "overview_mode_button");
    }

    private void OnEnterInspectionMode(InspectableObject inspectableObject)
    {
        SetInspectionModeUIEnabled(true);
    }

    private void SetOverviewModeUIEnabled(bool state)
    {
        if (FloorSwitchContainer == null || RoomNavigationContainer == null)
            return;

        Toggle(FloorSwitchContainer, state);
        Toggle(RoomNavigationContainer, state);
    }

    private void SetInspectionModeUIEnabled(bool state)
    {
        Toggle(CurrentRoomContainer, state);
        Toggle(ExitOverviewModeButton, state);
        Toggle(RoomNavigationContainer, state);
        Toggle(VolumeFlowRegulator, overviewModeManager.CurrentInspectedRadiator != null && state);
    }

    private void SetupButtons()
    {
        if (ToggleOverviewModeButton != null && overviewModeManager != null)
            ToggleOverviewModeButton.clicked += overviewModeManager.ToggleBetweenOverviewModeAndFirstPersonControllerCamera;

        if (ExitOverviewModeButton != null)
            ExitOverviewModeButton.clicked += OnExitOverviewModeButtonClicked;
        Toggle(ExitOverviewModeButton, false);
    }

    private void OnExitOverviewModeButtonClicked()
    {
        if (overviewModeManager == null)
            return;

        overviewModeManager.ActivateFirstPersonMode();
        SetOverviewModeUIEnabled(false);
        SetInspectionModeUIEnabled(false);
    }

    private void SetupFloorSwitch()
    {
        FloorUpButton.clicked += FloorUp;
        floorManager.SwitchedFloorAction += UpdateCurrentFloorLabel;
        FloorDownButton.clicked += FloorDown;
    }

    private void RegisterRoomInspectionButtons()
    {
        Room[] rooms = Object.FindObjectsByType<Room>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID);
        if (rooms == null)
        {
            Debug.LogError("Rooms could not be found. Make sure the Room scripts are correctly added to the necessary game objects");
            return;
        }

        foreach (RoomNavigationButton roomInspectionButton in this.Query<RoomNavigationButton>().ToList())
        {
            Room linkedRoom = rooms.First(room => room.RoomType == roomInspectionButton.RoomType);
            linkedRoom.TemperatureChanged += roomInspectionButton.SetTemperatureLabel;

            roomInspectionButton.Q<Button>().clicked += () => { overviewModeManager.StartActivateLinkedRoomAndRadiatorInspectionCamera(linkedRoom); };
        }
    }

    private void UpdateCurrentRoomLabel(InspectableObject inspectableObject)
    {
        if (inspectableObject == null)
            return;

        this.Q<Label>("CurrentRoomLabel").text = LocalizationManager.Instance.GetLocalizedString("rooms", Regex.Replace(inspectableObject.GetRoom()?.RoomType.ToString(), "(?<!^)([A-Z])", "_$1").ToLower());
    }

    private void UpdateCurrentFloorLabel(FloorData currentFloorData)
    {
        string floorType = ConvertUpperCamelCaseToLowerSnakeCase(currentFloorData.FloorType.ToString());
        this.Q<Label>("CurrentFloorLabel").text = LocalizationManager.Instance.GetLocalizedString("ui", $"floor_{floorType}");
    }

    private void FloorUp()
    {
        floorManager.CycleFloor(FloorDirection.Up);

        overviewModeManager.SetOverviewModeCameraOffset(floorManager.GetFirstActiveFloor());
        AudioService.Instance.PlayAudio(floorSwitchSound, "World");
    }

    private void FloorDown()
    {
        floorManager.CycleFloor(FloorDirection.Down);

        overviewModeManager.SetOverviewModeCameraOffset(floorManager.GetFirstActiveFloor());
        AudioService.Instance.PlayAudio(floorSwitchSound, "World");
    }

    private static void Toggle(VisualElement visualElement, bool state)
    {
        if (visualElement == null)
            return;

        visualElement.AddToClassList(state ? "enabled" : "disabled");
        visualElement.RemoveFromClassList(state ? "disabled" : "enabled");
    }

    private static string ConvertUpperCamelCaseToLowerSnakeCase(string text)
    {
        return Regex.Replace(Regex.Replace(text, "(.)([A-Z][a-z]+)", "$1_$2"), "([a-z0-9])([A-Z])", "$1_$2").ToLower();
    }

    private void Hide_Handler()
    {
        this.Hide();
    }

    private void LessonServiceOnLessonFinished_Handler()
    {
        Hide_Handler();
    }
}
