using System.Collections.Generic;
using System.Linq;
using BlueTea.Core.ActionCategories;
using BlueTea.Core.Interactables;
using BlueTea.Core.Interactables.Utility;
using VirtualStudio.Actions;
using VirtualStudio.Models;

[Action("0.1.0", "Highlights a specific radiator part")]
public class ShowTemperatureReadingClampAction : Action
{
    public override string ActionCategory => new Interaction().Name;
    
    public string[] TargetObjects { get; set; }
    public bool ShowTemperatureReadingClamp { get; set; }

    public override void Execute()
    {
        base.Execute();

        List<Interactable> radiators = InteractablesUtility.FindInteractablesWithNames(TargetObjects);
        foreach (Interactable radiator in radiators)
        {
            foreach (TemperatureReadingClamp temperatureReadingClamp in radiator.GetComponentsInChildren<TemperatureReadingClamp>(true))
            {
                temperatureReadingClamp.gameObject.SetActive(ShowTemperatureReadingClamp);
            }
        }

        OnFinished();
    }
    
    public ActionPropertyInformation TargetObjectsInfo() =>
        new ActionPropertyInformation
        {
            Description = "The target radiator objects.",
            Choices = new List<ActionPropertyChoice>()
            {
                new ActionPropertyChoice(new string[] {typeof(BlueTea.WijTechniek.Tags.Radiator).FullName}, ChoiceType.Tag),
                new ActionPropertyChoice(new string[] {"All"}, ChoiceType.String),
            },
            DefaultValue = new List<string>
            {
                InteractablesUtility.FindAllInteractablesIdsWithTags(new BlueTea.WijTechniek.Tags.Radiator()).FirstOrDefault()
            },
            Type = ActionPropertyType.Interactables
        };
    
    protected ActionPropertyInformation ShowTemperatureReadingClampInfo() =>
        new ActionPropertyInformation
        {
            Description = "Should clamp be visible yes or no?",
            DefaultValue = false,
            Type = ActionPropertyType.Boolean
        };
}
