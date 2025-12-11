using BlueTea.Core.ActionCategories;
using VirtualStudio.Actions;

[Action("0.1.0", "Enable or disable a specific UI element.")]
public class UIToggleAction : AbstractUIAction
{
    public override string ActionCategory => new Interaction().Name;
    
    public bool Enable { get; set; }

    public override void Execute()
    {
        if (!TryFindTargetUIElement())
            return;

        TargetVisualElement.SetEnabled(Enable);
        OnFinished();
    }
    
    public ActionPropertyInformation EnableInfo() =>
        new ActionPropertyInformation
        {
            Description = "Enable or disable the UI element",
            DefaultValue = true,
            Type = ActionPropertyType.Boolean
        };
}
