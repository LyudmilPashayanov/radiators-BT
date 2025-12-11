using System.Collections.Generic;
using System.Linq;
using BlueTea.Core.Interactables;
using BlueTea.Core.Interactables.Utility;
using UnityEngine;
using VirtualStudio.Actions;
using VirtualStudio.Models;

[Action("0.1.0", "Set the click state of world objects.")]
public class SetInspectableObjectsClickStateAction : Action
{
    public string[] TargetObjects { get; set; }
    
    public bool Clickable { get; set; }

    public override void Initialize()
    {
        base.Initialize();
    }

    public override void Execute()
    {
        base.Execute();

        List<Interactable> inspectables = InteractablesUtility.FindInteractablesWithNames(TargetObjects);
        foreach (Interactable inspectableObject in inspectables)
        {
            foreach (Collider col in inspectableObject.GetComponentsInChildren<Collider>())
            {
                col.enabled = Clickable;
            }
        }

        OnFinished();
    }
    
    public ActionPropertyInformation TargetObjectsInfo() =>
        new ActionPropertyInformation
        {
            Description = "The target objects.",
            Choices = new List<ActionPropertyChoice>()
            {
                new ActionPropertyChoice(new string[] {typeof(BlueTea.Core.Tags.Mesh).FullName}, ChoiceType.Tag),
                new ActionPropertyChoice(new string[] {"All"}, ChoiceType.String),
            },
            DefaultValue = new List<string>
            {
                InteractablesUtility.FindAllInteractablesIdsWithTags(new BlueTea.Core.Tags.Mesh()).FirstOrDefault()
            },
            Type = ActionPropertyType.Interactables
        };
    
    
    public ActionPropertyInformation ClickableInfo() =>
        new ActionPropertyInformation
        {
            Description = "Set the clickable state of the selected inspectable objects. (note: When set to false the object can not be clicked)",
            DefaultValue = true,
            Type = ActionPropertyType.Boolean
        };

}
