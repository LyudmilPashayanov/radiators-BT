using System.Collections.Generic;
using System.Linq;
using BlueTea.Core.ActionCategories;
using BlueTea.Core.Interactables;
using BlueTea.Core.Interactables.Utility;
using UnityEngine;
using VirtualStudio.Actions;
using VirtualStudio.Actions.Constraints;
using VirtualStudio.Models;

[Action("0.1.0", "Set the volume flow of the given radiator.")]
public class SetRadiatorVolumeFlowAction : Action
{
    public override string ActionCategory => new Interaction().Name;
    
    public string[] TargetObjects { get; set; }
    public float VolumeFlow { get; set; }

    private HeatingSystem heatingSystem;
    
    protected List<Interactable> radiators;

    public override void Initialize()
    {
        base.Initialize();
        
        heatingSystem = Object.FindFirstObjectByType<HeatingSystem>();
        radiators = InteractablesUtility.FindInteractablesWithNames(TargetObjects);

        if (TargetObjects.ToList().Contains("All"))
        {
            radiators = InteractablesUtility.FindAllInteractablesWithTags(new BlueTea.WijTechniek.Tags.Radiator());
        }
        else
        {
            radiators = InteractablesUtility.FindInteractablesWithNames(TargetObjects);
        }
    }

    public override void Execute()
    {
        base.Execute();

        foreach (Radiator radiator in radiators)
            radiator.VolumeFlow = VolumeFlow / GetVolumeFlowMaximumValue();

        if (heatingSystem != null)
            heatingSystem.UpdateRoomTemperatures();

        OnFinished();
    }

    private int GetVolumeFlowMaximumValue()
    {
        heatingSystem = Object.FindFirstObjectByType<HeatingSystem>();
        return heatingSystem != null ? heatingSystem.VolumeFlowMaximumValue : 0;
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

    public ActionPropertyInformation VolumeFlowInfo() =>
        new ActionPropertyInformation
        {
            Description = "Volume flow of the radiator",
            DefaultValue = GetVolumeFlowMaximumValue() / 2,
            Constraints = new Constraint[] { new Between(0, GetVolumeFlowMaximumValue()) },
            Type = ActionPropertyType.Float
        };
}