using System.Collections.Generic;
using System.Linq;
using BlueTea.Core.ActionCategories;
using BlueTea.Core.Interactables;
using BlueTea.Core.Interactables.Utility;
using UnityEngine;
using VirtualStudio.Actions;
using VirtualStudio.Models;

[Action("0.1.0", "Check the temperature of rooms.")]
public class CheckRoomTemperatureAction : Action
{
    public override string ActionCategory => new Interaction().Name;
    
    public string[] TargetObjects { get; set; }
    public float Temperature { get; set; }
    public float Tolerance { get; set; }
    
    public List<Interactable> Interactables;
    
    public override void Initialize()
    {
        base.Initialize();
        
        if (TargetObjects != null)
            Interactables = TargetObjects.Contains("All") ? InteractablesUtility.FindAllInteractablesWithTags(new BlueTea.WijTechniek.Tags.Room()) : InteractablesUtility.FindInteractablesWithNames(TargetObjects);
    }

    public override void Execute()
    {
        base.Execute();

        foreach (Interactable interactable in Interactables)
        {
            Room room = interactable.GetComponent<Room>();
            
            if (Mathf.Abs(room.Temperature - Temperature) < Tolerance)
                continue;

            HeatingSystem.OnSystemIncorrect?.Invoke();
            OnFinished();
            return;
        }

        HeatingSystem.OnSystemCorrect?.Invoke();
        OnFinished();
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
            Type = ActionPropertyType.Int
        };

    public ActionPropertyInformation ToleranceInfo() =>
        new ActionPropertyInformation
        {
            Description = "How much can the room temperature deviate from the temperature to check for",
            DefaultValue = 1,
            Type = ActionPropertyType.Int
        };
}