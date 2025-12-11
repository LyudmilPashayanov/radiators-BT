using System.Linq;
using System.Text.RegularExpressions;
using BlueTea.Core.Services;
using HeatingSystemSettings;
using UnityEngine;
using UnityEngine.UIElements;
using Component = BlueTea.UIFramework.Component;

[UxmlElement]
public partial class RoomNavigationButton : Component
{ 
    [UxmlAttribute] public string Icon { get; set; }
    [UxmlAttribute] public RoomType RoomType { get; set; }
    public Label RoomLabel;
    public VisualElement RoomIcon;
    public Label TemperatureLabel;

    protected override void Initialize()
    {
        base.Initialize();
        SetRoomLabel();
        SetRoomIcon(Icon);
    }

    public override void Refresh()
    {
        base.Refresh();
        SetRoomLabel();
    }

    private void SetRoomLabel()
    {
        if (RoomLabel != null)
            RoomLabel.text = LocalizationManager.Instance.GetLocalizedString("rooms", Regex.Replace(RoomType.ToString(), "(?<!^)([A-Z])", "_$1").ToLower());
    }

    private void SetRoomIcon(string classList)
    {
        if (string.IsNullOrEmpty(classList))
            return;

        classList.Split(' ').ToList().ForEach(className => RoomIcon?.AddToClassList(className));
    }

    public void SetTemperatureLabel(float temperature)
    {
        if (TemperatureLabel == null)
            return;
        
        TemperatureLabel.style.color = GameService.GetServiceSetting<HeatingSystemServiceSettings>().TemperatureGradient.Evaluate((temperature - 15) / (25 - 15));
        
        TemperatureLabel.text = $"{Mathf.Round(temperature)}°C";
    }
}
