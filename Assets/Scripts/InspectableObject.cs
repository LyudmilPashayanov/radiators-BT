using BlueTea.Core.Interactables;
using Cinemachine;
using UnityEngine;

public class InspectableObject : Interactable
{
    [HideInInspector]
    public CinemachineVirtualCamera InspectionCamera;
    private OverviewModeManager overviewModeManager;

    private void Start()
    {
        InspectionCamera = GetComponentInChildren<CinemachineVirtualCamera>();
        overviewModeManager = FindObjectOfType<OverviewModeManager>();
    }

    public override void OnClick()
    {
        base.OnClick();
        
        SetAsActiveInspectionCamera();
    }

    public void SetAsActiveInspectionCamera()
    {
        if (overviewModeManager != null)
            overviewModeManager.ActivateInspectionMode(this);
    }

    public Room GetRoom()
    {
        return GetComponentInParent<Room>();
    }
}
