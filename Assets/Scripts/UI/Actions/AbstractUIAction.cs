using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using VirtualStudio.Actions;
using VirtualStudio.Models;

public abstract class AbstractUIAction : Action
{
    public string UiElement { get; set; }
    
    protected VisualElement TargetVisualElement;

    private List<string> GetChoices()
    {
        List<string> choicesList = new List<string>();

        UIDocument uiDocument = Object.FindAnyObjectByType<UIDocument>();

        if (uiDocument != null)
        {
            choicesList.AddRange(uiDocument.rootVisualElement.Query<VisualElement>().ToList().Select(visualElement => visualElement.name));
        }

        return choicesList;
    }

    protected bool TryFindTargetUIElement()
    {
        UIDocument uiDocument = Object.FindAnyObjectByType<UIDocument>();

        if (uiDocument == null)
        {
            OnFinished();
            return false;
        }

        TargetVisualElement = uiDocument.rootVisualElement.Q<VisualElement>(UiElement);

        if (TargetVisualElement == null)
        {
            OnFinished();
            return false;
        }

        return true;
    }
    
    public ActionPropertyInformation UiElementInfo() =>
        new ActionPropertyInformation
        {
            Description = "The UI element",
            Choices = new List<ActionPropertyChoice>
            {
                new ActionPropertyChoice(GetChoices().ToArray(), ChoiceType.String) 
            },
            DefaultValue = new List<string>
            {
                GetChoices().FirstOrDefault()
            },
        };
}
