using System.Collections.Generic;
using System.Linq;
using BlueTea.Core.ActionCategories;
using BlueTea.Core.Interactables;
using BlueTea.Core.Interactables.Utility;
using UnityEngine;
using VirtualStudio.Actions;
using VirtualStudio.Actions.Constraints;
using VirtualStudio.Models;

[Action("0.1.0", "Enable or disable the Overview mode")]
public class OverviewModeAction : Action
{
    public override string ActionCategory => new Interaction().Name;
    
  //  private OverviewModeManager overviewModeManager;

    public bool Enable { get; set; }

    public override void Initialize()
    {
        base.Initialize();

        // overviewModeManager = Object.FindAnyObjectByType<OverviewModeManager>();
        //
        // if (overviewModeManager != null)
        //     return;

        Debug.LogError("Overview mode manager could not be found in the scene. Please add it.");
        OnFinished();
    }

    public override void Execute()
    {
        base.Execute();

        // if (Enable)
        //     overviewModeManager.ActivateOverviewMode();
        // else
        //     overviewModeManager.ActivateFirstPersonMode();

        OnFinished();
    }
    
    public ActionPropertyInformation EnableInfo() =>
        new ActionPropertyInformation
        {
            Description = "Enable or disable the overview mode",
            DefaultValue = true,
            Type = ActionPropertyType.Boolean
        };
}
