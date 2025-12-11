using BlueTea.Core.ActionCategories;
using UnityEngine.UIElements;
using VirtualStudio.Actions;

[Action("0.1.0", "Wait for the user to click on a specific UI element.")]
public class UIClickAction : AbstractUIAction
{
    public override string ActionCategory => new Interaction().Name;
    
    public bool Automate { get; set; }
    
    public override void Execute()
    {
        base.Execute();

        if (!TryFindTargetUIElement())
            return;

        if (Automate)
        {
            NavigationSubmitEvent navigationSubmitEvent = new NavigationSubmitEvent()
            {
                target = TargetVisualElement.Q<Button>(),
            };
            navigationSubmitEvent.target.SendEvent(navigationSubmitEvent);
            OnFinished();
        }
        else
        {
            TargetVisualElement.RegisterCallback<ClickEvent>(ClickEvent_Handler, TrickleDown.TrickleDown);
        }
    }

    private void ClickEvent_Handler(ClickEvent clickEvent)
    {
        TargetVisualElement.UnregisterCallback<ClickEvent>(ClickEvent_Handler, TrickleDown.TrickleDown);
        OnFinished();
    }
    
    public ActionPropertyInformation AutomateInfo() =>
        new ActionPropertyInformation
        {
            Description = "Should this be performed without user input?",
            DefaultValue = false,
            Type = ActionPropertyType.Boolean
        };
}