using System;
using System.Linq;
using BlueTea.Core.Tags;
using HeatingSystemSettings;
using UnityEngine;

public class Radiator : InspectableObject
{
    private float volumeFlow;
    [SerializeField] private float baseVolumeFlow = 0.75f;

    public Action OnVolumeFlowChanged;
    public float Power = 2.0f;
    public float PowerOutput;

    private float volumeFlowIncrement;

    public float VolumeFlow
    {
        get { return volumeFlow; }
        set
        {
            volumeFlow = Mathf.Clamp(value, 0f, 1f);
            OnVolumeFlowChanged?.Invoke();
        }
    }

    private void Awake()
    {
        volumeFlow = baseVolumeFlow;
    }

    public void SetRadiatorPart(RadiatorPart part, RadiatorPartLocationType radiatorPartLocationType)
    {
        RadiatorPartSpawnLocation radiatorPartSpawnLocation = GetComponentsInChildren<RadiatorPartSpawnLocation>().First(spawnLocation => spawnLocation.RadiatorPartLocationType == radiatorPartLocationType);

        if (radiatorPartSpawnLocation.transform.childCount > 0)
            Destroy(radiatorPartSpawnLocation.transform.GetChild(0).gameObject);

        if (part == null)
            return;

        Instantiate(part, radiatorPartSpawnLocation.transform);
    }

    public RadiatorPart GetRadiatorPart(RadiatorPartLocationType radiatorPartLocationType)
    {
        foreach (RadiatorPartSpawnLocation radiatorPartSpawnLocation in GetComponentsInChildren<RadiatorPartSpawnLocation>())
        {
            if (radiatorPartSpawnLocation.RadiatorPartLocationType == radiatorPartLocationType)
            {
                return radiatorPartSpawnLocation.GetComponentInChildren<RadiatorPart>();
            }
        }

        return null;
    }

    public void ApplyRadiatorTemplate(HeatingSystemServiceSettings.RadiatorTemplate radiatorTemplate)
    {
        foreach (RadiatorPartSpawnLocation radiatorPartSpawnLocation in GetComponentsInChildren<RadiatorPartSpawnLocation>())
        {
            if (radiatorPartSpawnLocation.transform.childCount > 0)
                Destroy(radiatorPartSpawnLocation.transform.GetChild(0).gameObject);

            switch (radiatorPartSpawnLocation.RadiatorPartLocationType)
            {
                case RadiatorPartLocationType.UpperLeft:
                    SetRadiatorPart(radiatorTemplate.UpperLeftPart, radiatorPartSpawnLocation.RadiatorPartLocationType);
                    break;
                case RadiatorPartLocationType.UpperRight:
                    SetRadiatorPart(radiatorTemplate.UpperRightPart, radiatorPartSpawnLocation.RadiatorPartLocationType);
                    break;
                case RadiatorPartLocationType.LowerLeft:
                    SetRadiatorPart(radiatorTemplate.LowerLeftPart, radiatorPartSpawnLocation.RadiatorPartLocationType);
                    break;
                case RadiatorPartLocationType.LowerRight:
                    SetRadiatorPart(radiatorTemplate.LowerRightPart, radiatorPartSpawnLocation.RadiatorPartLocationType);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}