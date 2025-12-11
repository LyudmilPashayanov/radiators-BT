using System;
using System.Collections.Generic;
using BlueTea.Gameplay.Locations;
using HeatingSystemSettings;
using UnityEngine;

public class Room : Location
{
    public RoomType RoomType;
    public float Temperature { get; set; }
    public Action<float> TemperatureChanged;
    public List<Radiator> Radiators = new List<Radiator>();
    public int RoomSize { get; private set; }
    public float BaseTemperature = 15f;

    public TemperatureLabel label;
    public Vector3 labelOffset;

    protected void Awake()
    {
        RoomSize = Radiators.Count;
        Temperature = BaseTemperature;
        Instantiate(label, transform).transform.position += labelOffset;
        SetupRoomRadiators();
    }

    private void SetupRoomRadiators()
    {
        foreach (Radiator radiator in Radiators)
        {
            radiator.OnVolumeFlowChanged += SetTemperature;
        }
    }

    protected void OnDestroy()
    {
        foreach (Radiator radiator in Radiators)
        {
            radiator.OnVolumeFlowChanged -= SetTemperature;
        }
    }

    public void SetTemperature()
    {
        TemperatureChanged?.Invoke(Temperature);
    }

    public void SetRadiatorTemplate(HeatingSystemServiceSettings.RadiatorTemplate radiatorTemplate)
    {
        foreach (Radiator radiator in Radiators)
        {
            radiator.ApplyRadiatorTemplate(radiatorTemplate);
        }
    }
}