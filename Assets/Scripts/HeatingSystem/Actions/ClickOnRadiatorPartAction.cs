using System.Collections.Generic;
using System.Linq;
using BlueTea.Core.ActionCategories;
using BlueTea.Core.Interactables;
using VirtualStudio.Actions;
using VirtualStudio.Models;

[Action("0.1.0", "Waits for the user to click on specific radiator part for the selected radiator.")]
public class ClickOnRadiatorPartAction : RadiatorPartAction
{
    public override string ActionCategory => new Interaction().Name;

    public bool Automate { get; set; }

    public string AllOrAny { get; set; }

    private List<RadiatorPart> clickedRadiatorParts;

    public override void Execute()
    {
        base.Execute();
        clickedRadiatorParts = new List<RadiatorPart>();
        foreach (RadiatorPart radiatorPart in RadiatorParts)
        {
            if (radiatorPart == null)
            {
                OnFinished();
                return;
            }

            if (Automate == false)
            {
                radiatorPart.Clicked += RadiatorPartToClickOnClickUp_Handler;
            }
            else
            {
                radiatorPart.Clicked += RadiatorPartToClickOnClickUp_Handler;
                radiatorPart.OnClick();
            }
        }
    }

    private void RadiatorPartToClickOnClickUp_Handler(Interactable radiatorPart)
    {
        if (radiatorPart != null)
            radiatorPart.Clicked -= RadiatorPartToClickOnClickUp_Handler;

        if (AllOrAny == "Any")
            OnFinished();
        else
        {
            clickedRadiatorParts.Add((RadiatorPart) radiatorPart);

            if (clickedRadiatorParts.SequenceEqual(RadiatorParts))
                OnFinished();
        }
    }

    public override void OnFinished()
    {
        foreach (RadiatorPart radiatorPart in RadiatorParts)
        {
            radiatorPart.Clicked -= RadiatorPartToClickOnClickUp_Handler;
        }

        base.OnFinished();
    }

    public ActionPropertyInformation AutomateInfo() =>
        new ActionPropertyInformation
        {
            Description = "Should this be performed without user input?",
            DefaultValue = false,
            Type = ActionPropertyType.Boolean
        };

    public ActionPropertyInformation AllOrAnyInfo() =>
        new ActionPropertyInformation
        {
            Description = "If set to Any, action finishes when one object is clicked, otherwise wait for all objects to be clicked",
            DefaultValue = "All",
            Choices = new List<ActionPropertyChoice>()
            {
                new ActionPropertyChoice(new string[] {"Any", "All"}, ChoiceType.String)
            },
            Type = ActionPropertyType.String
        };
}
