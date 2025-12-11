using BlueTea.Core.Services;
using HeatingSystemSettings;
using TMPro;
using UnityEngine;

public class TemperatureLabel : MonoBehaviour
{
    private Room room;
    private TextMeshProUGUI temperatureLabel;
    private Camera camera;
    private HeatingSystemServiceSettings heatingServiceSettings;

    public void Start()
    {
        heatingServiceSettings = GameService.GetServiceSetting<HeatingSystemServiceSettings>();
        room = GetComponentInParent<Room>();
        temperatureLabel = GetComponentInChildren<TextMeshProUGUI>();
        room.TemperatureChanged += TemperatureChanged;
        TemperatureChanged(room.Temperature);
        gameObject.SetActive(false);
        camera = Camera.main;
    }

    private void TemperatureChanged(float temperature)
    {
        if (room != null && temperatureLabel != null)
            temperatureLabel.text = $"{Mathf.Round(temperature)}°";

        float maximumRoomTemperature = room.BaseTemperature + HeatingSystem.TEMPERATURE_RANGE;
        temperatureLabel.color = heatingServiceSettings.TemperatureGradient.Evaluate((temperature - room.BaseTemperature) / (maximumRoomTemperature - room.BaseTemperature));
    }

    public void Update()
    {
        if (camera != null)
            transform.forward = -camera.transform.forward;
    }
}
