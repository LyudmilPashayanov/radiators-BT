using System.Collections.Generic;
using System.Linq;
using BlueTea.Core.Interactables;
using BlueTea.Core.Interactables.Utility;
using VirtualStudio.Actions;
using VirtualStudio.Models;

public abstract class RadiatorPartAction : Action
{
    public string[] TargetObjects { get; set; }
    public string[] RadiatorPartLocations { get; set; }

    protected List<RadiatorPart> RadiatorParts;

    protected List<Interactable> radiators;

    public override void Initialize()
    {
        base.Initialize();
        
        RadiatorParts = new List<RadiatorPart>();
        radiators = InteractablesUtility.FindInteractablesWithNames(TargetObjects);

        foreach (Radiator radiatorAsInteractable in radiators)
        {
            Radiator radiator = radiatorAsInteractable as Radiator;
            if (RadiatorPartLocations.ToList().Contains("All"))
            {
                foreach (RadiatorPartLocationType radiatorPartLocationType in (RadiatorPartLocationType[]) System.Enum.GetValues(typeof(RadiatorPartLocationType)))
                {
                    RadiatorPart radiatorPart = radiator.GetRadiatorPart(radiatorPartLocationType);

                    if (radiatorPart != null)
                        RadiatorParts.Add(radiatorPart);
                }
            }
            else
            {
                foreach (string radiatorPartLocation in RadiatorPartLocations)
                {
                    RadiatorPart radiatorPart = radiator.GetRadiatorPart((RadiatorPartLocationType) System.Enum.Parse(typeof(RadiatorPartLocationType), radiatorPartLocation));
                    if (radiatorPart != null)
                        RadiatorParts.Add(radiatorPart);
                }
            }
        }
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

    public ActionPropertyInformation RadiatorPartLocationsInfo() =>
        new ActionPropertyInformation
        {
            Description = "Which radiator corners should be used?",
            DefaultValue = "All",
            Type = ActionPropertyType.String,
            Choices = new List<ActionPropertyChoice>
            {
                new ActionPropertyChoice(System.Enum.GetNames(typeof(RadiatorPartLocationType)), ChoiceType.String),
                new ActionPropertyChoice(new string[] {"All"}, ChoiceType.String)
            }
        };
}
