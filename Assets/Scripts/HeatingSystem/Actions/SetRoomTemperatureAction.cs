using System.Collections.Generic;
using System.Linq;
using BlueTea.Core.ActionCategories;
using BlueTea.Core.Interactables;
using BlueTea.Core.Interactables.Utility;
using UnityEngine;
using VirtualStudio.Actions;
using VirtualStudio.Actions.Constraints;
using VirtualStudio.Models;

[Action("0.1.0", "Set the temperature of a room.(Only works with dynamic balancing)")]
public class SetRoomTemperatureAction : Action
{
    public override string ActionCategory => new Interaction().Name;
    
    public string[] TargetObjects { get; set; }
    
    public float Temperature { get; set; }

    private HeatingSystem heatingSystem;

    public override void Initialize()
    {
        base.Initialize();
        heatingSystem = Object.FindAnyObjectByType<HeatingSystem>(FindObjectsInactive.Include);
    }

    public override void Execute()
    {
        base.Execute();
;
        List<Interactable> rooms = InteractablesUtility.FindInteractablesWithNames(TargetObjects);
        foreach (Interactable interactable in rooms)
        {
            Room room = interactable.GetComponentInChildren<Room>();
            if (heatingSystem.HeatingMode == HeatingMode.Static)
            {
                //TODO Fix calculation for static
                Debug.LogError("Cannot calculate temperature of room when heating mode is set to static");
                //CalculateStaticHeatingSystemTemperature(room);
            }
            else
            {
                CalculateDynamicSystemTemperature(room);
            }
        }

        heatingSystem.UpdateRoomTemperatures();

        OnFinished();
    }

    private void CalculateDynamicSystemTemperature(Room room)
    {
        foreach (Radiator radiator in room.Radiators)
        {
            radiator.PowerOutput = (Temperature - room.BaseTemperature) / HeatingSystem.TEMPERATURE_MODIFIER;
            radiator.VolumeFlow = radiator.PowerOutput / radiator.Power;
        }
    }
    
    public ActionPropertyInformation TargetObjectsInfo() =>
        new ActionPropertyInformation
        {
            Description = "The target rooms.",
            Choices = new List<ActionPropertyChoice>()
            {
                new ActionPropertyChoice(new string[] {typeof(BlueTea.WijTechniek.Tags.Room).FullName}, ChoiceType.Tag),
                new ActionPropertyChoice(new string[] {"All"}, ChoiceType.String),
            },
            DefaultValue = new List<string>
            {
                InteractablesUtility.FindAllInteractablesIdsWithTags(new BlueTea.WijTechniek.Tags.Room()).FirstOrDefault()
            },
            Type = ActionPropertyType.Interactables
        };
    
    public ActionPropertyInformation TemperatureInfo() =>
        new ActionPropertyInformation
        {
            Description = "Temperature of the room",
            DefaultValue = 15,
            Constraints = new Constraint[] { new Between(15, 25) },
            Type = ActionPropertyType.Int
        };
}