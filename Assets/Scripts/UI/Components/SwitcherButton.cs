using UnityEngine.UIElements;
using Component = BlueTea.UIFramework.Component;

[UxmlElement]
public partial class SwitcherButton : Component
{
    public Button Button;
    public Label SwitcherButtonLabel;
    [UxmlAttribute] public string Icon { get; set; }
    
    [UxmlAttribute] public string Label { get; set; }
    public VisualElement SwitcherButtonIcon;

    protected override void Initialize()
    {
        base.Initialize();
        SetLabel();
        SetIcon();
    }

    private void SetLabel()
    {
        if (SwitcherButtonLabel != null)
            SwitcherButtonLabel.text = Label;
    }

    private void SetIcon()
    {
        SwitcherButtonIcon?.AddToClassList(Icon);
    }
}