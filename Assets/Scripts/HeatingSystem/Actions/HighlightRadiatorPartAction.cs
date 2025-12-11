using System.Collections.Generic;
using System.Linq;
using BlueTea.Core.Interactables;
using BlueTea.Core.Interactables.Utility;
using BlueTea.Highlight;
using BlueTea.Highlight.Actions.ActionCategories;
using HighlightPlus;
using UnityEngine;
using VirtualStudio.Actions;
using VirtualStudio.Actions.Constraints;
using VirtualStudio.Models;

[Action("0.1.0", "Highlights a specific radiator part")]
public class HighlightRadiatorPartAction : RadiatorPartAction
{
    public override string ActionCategory => new Highlighting().Name;
    
    public string State { get; set; }
    public string Color { get; set; }
    public float BlinkFrequency { get; set; }
    
    public HighlightStates HighlightState;
    
    public override void Initialize()
    {
        base.Initialize();  
        
        if (string.IsNullOrEmpty(State))
            HighlightState = HighlightStates.Off;
        else
            HighlightState = (HighlightStates) System.Enum.Parse(typeof(HighlightStates), State, true);
     }

    public override void Execute()
    {
        base.Execute();

        if (radiators == null || radiators.Count <= 0)
        {
            Debug.LogError("No interactables found cannot highlight");
            return;
        }

        HighlightProfile highlightProfile = Resources.Load<HighlightProfile>("Highlight");
            
        string highlightColorWithPrefix = Color.StartsWith("#") ? Color : $"#{Color}";
        ColorUtility.TryParseHtmlString(highlightColorWithPrefix, out Color parsedHighlightColor);

        foreach (RadiatorPart interactable in RadiatorParts)
        {
            Highlighter highlighter = interactable.gameObject.GetComponent<Highlighter>();
            highlighter ??= interactable.gameObject.AddComponent<Highlighter>();
            highlighter.SetupHighlight(HighlightState, parsedHighlightColor, highlightProfile, BlinkFrequency);
        }
        
        OnFinished();
    }
    
    public ActionPropertyInformation StateInfo() =>
        new ActionPropertyInformation
        {
            Description = "The state of the highlight",
            DefaultValue = HighlightStates.On.ToString(),
            Type = ActionPropertyType.String,
            Choices = new List<ActionPropertyChoice>
            {
                new ActionPropertyChoice(System.Enum.GetNames(typeof(HighlightStates)), ChoiceType.String)
            }
        };

    public ActionPropertyInformation ColorInfo() =>
        new ActionPropertyInformation
        {
            Description = "The color of the highlight",
            DefaultValue = $"#{ColorUtility.ToHtmlStringRGB(UnityEngine.Color.green)}",
            Type = ActionPropertyType.Color
        };

    public ActionPropertyInformation BlinkFrequencyInfo() =>
        new ActionPropertyInformation
        {
            Description = "How fast should the blink be in seconds state",
            DefaultValue = 1.5f,
            Constraints = new Constraint[] {new GreaterThan(0)},
            Type = ActionPropertyType.Float,
        };
}
