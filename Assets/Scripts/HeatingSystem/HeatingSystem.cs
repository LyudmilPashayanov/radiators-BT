using System;
using System.Collections.Generic;
using System.Linq;
using BlueTea.Core.Api;
using BlueTea.Core.Audio;
using BlueTea.Core.Services;
using HeatingSystemSettings;
using UnityEngine;

public class HeatingSystem : MonoBehaviour
{
    [Header("Sounds")]
    [SerializeField] private AudioClip switchToDynamicSystemSound;
    [SerializeField] private AudioClip switchToStaticSystemSound;
    [SerializeField] private AudioClip volumeUpButtonSound;
    [SerializeField] private AudioClip volumeDownButtonSound;

    public const float TEMPERATURE_MODIFIER = 5f;
    public const int TEMPERATURE_RANGE = 10;

    private const float MIN_TEMPERATURE = 15f;
    private const float MAX_TEMPERATURE = 25f;

    public static Action OnSystemCorrect;
    public static Action OnSystemIncorrect;

    public Action RoomTemperaturesRecalculated;

    public List<Radiator> Radiators;
    [Range(1, 100)]
    public int VolumeFlowMaximumValue = 10;

    public float VolumeFlowIncrement { get; private set; }
    public HeatingMode HeatingMode { get; private set; }

    private Room[] rooms;
    private HeatingSystemServiceSettings.RadiatorTemplate StaticRadiatorTemplate { get; set; }
    private HeatingSystemServiceSettings.RadiatorTemplate DynamicRadiatorTemplate { get; set; }
    [SerializeField]
    private int MaximumBoilerPowerOutput = 15;

    private float[,] graphWeights; // Graph adjacency matrix

    private void Start()
    {
        HeatingMode = HeatingMode.Static;
        VolumeFlowIncrement = (float) Math.Round((double) 1 / VolumeFlowMaximumValue, 2);
        rooms = FindObjectsByType<Room>(FindObjectsSortMode.None);

        foreach (Radiator radiator in Radiators)
        {
            radiator.OnVolumeFlowChanged += UpdateRoomTemperatures;
        }

        InitializeGraph();
        GetRadiatorTemplates();
        SetStaticRadiatorTemplate();
        UpdateRoomTemperatures();
    }

    private void GetRadiatorTemplates()
    {
        StaticRadiatorTemplate = GameService.GetServiceSetting<HeatingSystemServiceSettings>().StaticallyBalancedRadiatorTemplate;
        DynamicRadiatorTemplate = GameService.GetServiceSetting<HeatingSystemServiceSettings>().DynamicallyBalancedRadiatorTemplate;
    }

    public void SetHeatingMode(HeatingMode heatingMode)
    {
        PlaySwitchHeatingModeSound(heatingMode);
        HeatingMode = heatingMode;
        UpdateRoomTemperatures();
    }

    public void SetStaticRadiatorTemplate()
    {
        foreach (Room room in rooms)
        {
            room.SetRadiatorTemplate(StaticRadiatorTemplate);
        }
    }

    public void SetDynamicRadiatorTemplate()
    {
        foreach (Room room in rooms)
        {
            room.SetRadiatorTemplate(DynamicRadiatorTemplate);
        }
    }

    private void InitializeGraph()
    {
        int radiatorCount = Radiators.Count;
        graphWeights = new float[radiatorCount, radiatorCount];

        for (int i = 0; i < radiatorCount; i++)
        {
            for (int j = 0; j < radiatorCount; j++)
            {
                graphWeights[i, j] = CalculateEdgeWeight(i, j);
            }
        }
    }

    private float CalculateEdgeWeight(int fromIndex, int toIndex)
    {
        // Calculate the weight based on the order difference, reduce influence
        float weight = (float) Math.Abs(fromIndex - toIndex) / Radiators.Count;
        return weight * 0.1f; // Reduce influence by a factor of 10
    }

    public void UpdateRoomTemperatures()
    {
        if (rooms == null)
            return;

        if (HeatingMode == HeatingMode.Static)
            CalculateStaticSystemRoomTemperatures();
        else
            CalculateDynamicSystemRoomTemperatures();

        foreach (Room room in rooms)
        {
            room.SetTemperature();
        }

        RoomTemperaturesRecalculated?.Invoke();
    }

    public void CalculateStaticSystemRoomTemperatures()
    {
        int radiatorCount = Radiators.Count;
        float remainingPower = MaximumBoilerPowerOutput;

        // Initialize node weights based primarily on radiator VolumeFlow
        float[] nodeWeights = new float[radiatorCount];
        float totalVolumeFlow = Mathf.Max(1f, Radiators.Sum(r => r.VolumeFlow));

        for (int i = 0; i < radiatorCount; i++)
        {
            nodeWeights[i] = Radiators[i].VolumeFlow / totalVolumeFlow;
        }

        // Primary power distribution based on VolumeFlow
        for (int i = 0; i < radiatorCount; i++)
        {
            Radiators[i].PowerOutput = remainingPower * nodeWeights[i];
        }

        // Secondary adjustment based on graph weights
        for (int i = 0; i < radiatorCount; i++)
        {
            for (int j = i + 1; j < radiatorCount; j++)
            {
                float adjustment = Radiators[i].PowerOutput * graphWeights[i, j];
                Radiators[j].PowerOutput += adjustment;
                Radiators[i].PowerOutput -= adjustment * 0.05f; // Further reduce impact on source radiator
            }
        }

        SetRoomTemperatures();
    }

    private void CalculateDynamicSystemRoomTemperatures()
    {
        foreach (Radiator radiator in Radiators)
        {
            float powerOutput = radiator.VolumeFlow * radiator.Power;
            radiator.PowerOutput = powerOutput;
        }

        SetRoomTemperatures();
    }

    private void SetRoomTemperatures()
    {
        foreach (Room room in rooms)
        {
            room.Temperature = room.BaseTemperature;

            foreach (Radiator radiator in room.Radiators)
            {
                room.Temperature += radiator.PowerOutput * TEMPERATURE_MODIFIER / room.RoomSize;
            }

            room.Temperature = Mathf.Clamp(room.Temperature, MIN_TEMPERATURE, MAX_TEMPERATURE);
        }
    }

    public void PlaySwitchHeatingModeSound(HeatingMode newHeatingMode)
    {
        if(HeatingMode == newHeatingMode)
            return;
        
        AudioService.Instance.PlayAudio(switchToStaticSystemSound, "World");
        switch (newHeatingMode)
        {
            case HeatingMode.Static:
                AudioService.Instance.PlayAudio(switchToStaticSystemSound, "World");
                break;
            case HeatingMode.Dynamic:
                AudioService.Instance.PlayAudio(switchToDynamicSystemSound, "World");
                break;
        }
    }

    public void PlayIncreaseVolumeFlow()
    {
        AudioService.Instance.PlayAudio(volumeUpButtonSound, "World");
    }

    public void PlayDecreaseVolumeFlow()
    {
        AudioService.Instance.PlayAudio(volumeDownButtonSound, "World");
    }
}
