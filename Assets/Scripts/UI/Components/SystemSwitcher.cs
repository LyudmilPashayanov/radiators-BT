using System;
using UnityEngine;
using UnityEngine.UIElements;
using Component = BlueTea.UIFramework.Component;
using Object = UnityEngine.Object;

[UxmlElement]
public partial class SystemSwitcher : Component
{
    public SwitcherButton StaticSwitcherButton;
    public SwitcherButton DynamicSwitcherButton;
    private HeatingSystem heatingSystem;

    private Action staticButtonClickAction;
    private Action dynamicButtonClickAction;

    protected override void Initialize()
    {
        base.Initialize();
        heatingSystem = Object.FindObjectOfType<HeatingSystem>();

        if (heatingSystem == null)
        {
            Debug.LogWarning("Heating System could not be found, please check the scene.");
            return;
        }

        SetupButtons();
    }

    private void SetupButtons()
    {
        if (StaticSwitcherButton != null)
        {
            staticButtonClickAction = () => SetTemplate_Handler(StaticSwitcherButton, heatingSystem.SetStaticRadiatorTemplate, HeatingMode.Static);
            StaticSwitcherButton.Button.clicked += staticButtonClickAction;
        }

        if (DynamicSwitcherButton != null)
        {
            dynamicButtonClickAction = () => SetTemplate_Handler(DynamicSwitcherButton, heatingSystem.SetDynamicRadiatorTemplate, HeatingMode.Dynamic);
            DynamicSwitcherButton.Button.clicked += dynamicButtonClickAction;
        }

        SetButtonToggle(StaticSwitcherButton);
    }

    private void SetTemplate_Handler(SwitcherButton button, Action setRadiatorTemplateFunction, HeatingMode heatingMode)
    {
        if (heatingSystem != null)
        {
            heatingSystem.SetHeatingMode(heatingMode);
            setRadiatorTemplateFunction.Invoke();
        }

        SetButtonToggle(button);
    }

    private void SetButtonToggle(SwitcherButton switcherButton)
    {
        StaticSwitcherButton.Button.RemoveFromClassList("switcher-button--enabled");
        DynamicSwitcherButton.Button.RemoveFromClassList("switcher-button--enabled");

        switcherButton.Button.AddToClassList("switcher-button--enabled");
    }

    protected override void Destroy()
    {
        if (StaticSwitcherButton != null)
            StaticSwitcherButton.Button.clicked -= staticButtonClickAction;

        if (DynamicSwitcherButton != null)
            DynamicSwitcherButton.Button.clicked -= dynamicButtonClickAction;
    }
}
