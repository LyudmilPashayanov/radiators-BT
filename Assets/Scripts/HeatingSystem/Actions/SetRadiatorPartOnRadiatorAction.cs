using System.Collections.Generic;
using System.Linq;
using BlueTea.Core.ActionCategories;
using BlueTea.Core.Api;
using BlueTea.Core.Interactables.Utility;
using HeatingSystemSettings;
using VirtualStudio.Actions;
using VirtualStudio.Models;

[Action("0.1.0", "Sets a radiator part on a specified radiator.")]
public class SetRadiatorPartOnRadiatorAction : Action
{
    public override string ActionCategory => new Interaction().Name;
    
    public string RadiatorPartToSet { get; set; }
    public string RadiatorToChange { get; set; }
    public string RadiatorPartInstallLocation { get; set; }

    public Radiator RadiatorTarget;
    public RadiatorPart RadiatorPartToSwap;
    
    public override void Initialize()
    {
        base.Initialize();
        RadiatorTarget = (Radiator)InteractablesUtility.FindInteractablesWithNames(new string[] {RadiatorToChange})[0];
        RadiatorPartToSwap = LevelService.GetServiceSetting<HeatingSystemServiceSettings>().FindRadiatorPartWithName(RadiatorPartToSet);
    }

    public override void Execute()
    {
        base.Execute();
        
        if (RadiatorTarget != null && RadiatorPartToSet != null)
            RadiatorTarget.SetRadiatorPart(RadiatorPartToSwap, (RadiatorPartLocationType)System.Enum.Parse(typeof(RadiatorPartLocationType), RadiatorPartInstallLocation));

        OnFinished();
    }

    public ActionPropertyInformation RadiatorPartToSetInfo() =>
        new ActionPropertyInformation
        {
            Description = "Which radiator part should installed on the radiator?",
            Choices = new List<ActionPropertyChoice>()
            {
                new ActionPropertyChoice(new string[] { typeof(BlueTea.WijTechniek.Tags.Radiator).FullName }, ChoiceType.Tag)
            },
            DefaultValue = InteractablesUtility.FindAllInteractablesIdsWithTags(new BlueTea.WijTechniek.Tags.Radiator()).FirstOrDefault(),
            Type = ActionPropertyType.Interactable
        };

    public ActionPropertyInformation RadiatorToChangeInfo() =>
        new ActionPropertyInformation
        {
            Description = "Which radiator should the part be installed on?",
            Choices = new List<ActionPropertyChoice>()
            {
                new ActionPropertyChoice(new string[] { typeof(BlueTea.WijTechniek.Tags.Radiator).FullName }, ChoiceType.Tag)
            },
            DefaultValue = InteractablesUtility.FindAllInteractablesIdsWithTags(new BlueTea.WijTechniek.Tags.Radiator()).FirstOrDefault(),
            Type = ActionPropertyType.Interactable
        };

    public ActionPropertyInformation RadiatorPartInstallLocationInfo() =>
        new ActionPropertyInformation
        {
            Description = "Which corner should the part be installed on?",
            DefaultValue = RadiatorPartLocationType.UpperLeft.ToString(),
            Choices = new List<ActionPropertyChoice>
            {
                new ActionPropertyChoice(System.Enum.GetNames(typeof(RadiatorPartLocationType)), ChoiceType.String)
            },
            Type = ActionPropertyType.String
        };
}
