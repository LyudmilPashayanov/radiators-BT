using BlueTea.Core.ActionCategories;
using UI;
using UnityEngine;
using VirtualStudio.Actions;
using Action = VirtualStudio.Models.Action;
using Object = UnityEngine.Object;

[Action("0.1.0", "Enable or disable temperature labels in overview mode")]
public class EnableTemperatureLabelsAction : Action
{ 
    public override string ActionCategory => new Interaction().Name;
    
    public bool Enable { get; set; }

    public override void Execute()
    {
        base.Execute();

        //OverviewModeUI overviewModeUI = Object.FindFirstObjectByType<OverviewModeUI>();
        //overviewModeUI.IsShowingTemperatureLabelEnabled = Enable;

        //OverviewModeManager overviewModeManager = Object.FindFirstObjectByType<OverviewModeManager>();

        foreach (TemperatureLabel temperatureLabel in Object.FindObjectsByType<TemperatureLabel>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            // if (overviewModeManager.OverviewModeState == OverviewModeState.Overview && Enable)
            //     temperatureLabel.gameObject.SetActive(true);
            // else
            //     temperatureLabel.gameObject.SetActive(false);
        }

        OnFinished();
    }
    
    public ActionPropertyInformation EnableInfo() =>
        new ActionPropertyInformation
        {
            Description = "Should temperature labels be visible in overview mode?",
            DefaultValue = true,
            Type = ActionPropertyType.Boolean
        };
}
