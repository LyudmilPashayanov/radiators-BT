using System;
using System.Collections;
using System.Linq;
using BlueTea.Core.Audio;
using BlueTea.Gameplay.PlayerControllers;
using BlueTea.UIFramework.Utility;
using Cinemachine;
using DG.Tweening;
using UnityEngine;

public class OverviewModeManager : MonoBehaviour
{
    public CinemachineVirtualCamera activeCamera;
    public Action OnEnterOverviewModeAction;
    public Action OnExitOverviewModeAction;
    public Action<InspectableObject> OnEnterInspectionMode;
    [HideInInspector]
    public Radiator CurrentInspectedRadiator;
    public OverviewModeState OverviewModeState = OverviewModeState.FirstPerson;

    [Header("Sounds")]
    [SerializeField] private AudioClip whooshSound;

    private FloorManager floorManager;
    private FirstPersonController firstPersonController;
    [SerializeField]
    private CinemachineVirtualCamera overviewModeCamera,
                                     firstPersonCamera;
    [SerializeField]
    private float cameraTranstionTime = 2;

    private void Awake()
    {
        InsertUtility.Add("InGameContent", new OverviewModeUI(), true);
        GetFirstPersonController();
        floorManager = GetComponentInChildren<FloorManager>();
        ActivateFirstPersonMode();
    }

    private void GetFirstPersonController()
    {
        firstPersonController = FindObjectOfType<FirstPersonController>();
    }

    private void SetActiveCamera(CinemachineVirtualCamera camera)
    {
        if (camera == null || activeCamera == camera)
            return;

        if (activeCamera != null)
        {
            activeCamera.Priority = 0;
            AudioService.Instance.PlayAudio(whooshSound, "World");
        }

        activeCamera = camera;
        activeCamera.Priority = 1;
    }

    public void ToggleBetweenOverviewModeAndFirstPersonControllerCamera()
    {
        if (activeCamera == overviewModeCamera)
            ActivateFirstPersonMode();
        else
            ActivateOverviewMode();
    }

    public void ActivateInspectionMode(InspectableObject inspectableObject)
    {
        CurrentInspectedRadiator = null;
        if (inspectableObject == null || inspectableObject.InspectionCamera == null)
            return;
        
        if (inspectableObject is Radiator radiator)
            CurrentInspectedRadiator = radiator;
        
        SetFirstPersonControllerActiveState(false);
        SetActiveCamera(inspectableObject.InspectionCamera);
        OnExitOverviewModeAction?.Invoke();
        OnEnterInspectionMode?.Invoke(inspectableObject);
        SetFirstPersonControllerActiveState(false);
        OverviewModeState = OverviewModeState.Inspection;
    }

    public void ActivateOverviewMode()
    {
        SetOverviewModeCameraOffset(floorManager.GetFirstActiveFloor());
        SetActiveCamera(overviewModeCamera);

        SetFirstPersonControllerActiveState(false);
        OnEnterOverviewModeAction?.Invoke();

        if (floorManager != null)
            floorManager.DisableFloor(FloorType.Roof);

        OverviewModeState = OverviewModeState.Overview;
    }

    public void ActivateFirstPersonMode()
    {
        SetFirstPersonControllerActiveState(true);
        SetActiveCamera(firstPersonCamera);
        CurrentInspectedRadiator = null;
        OnExitOverviewModeAction?.Invoke();

        if (floorManager != null)
            floorManager.EnableAllFloors();

        OverviewModeState = OverviewModeState.FirstPerson;
    }

    private void SetFirstPersonControllerActiveState(bool state)
    {
        if (firstPersonController == null)
            return;

        firstPersonController.enabled = state;
    }

    public void SetOverviewModeCameraOffset(FloorData activeFloorData)
    {
        Vector3 cameraOffset = activeFloorData.CameraOffset;
        DOTween.To(() => overviewModeCamera.GetCinemachineComponent<CinemachineOrbitalTransposer>().m_FollowOffset,
                   newOffset => overviewModeCamera.GetCinemachineComponent<CinemachineOrbitalTransposer>().m_FollowOffset = newOffset, cameraOffset, cameraTranstionTime);
    }

    public void StartActivateLinkedRoomAndRadiatorInspectionCamera(Room linkedRoom)
    {
        StopAllCoroutines();
        StartCoroutine(ActivateLinkedRoomAndRadiatorInspectionCamera(linkedRoom));
    }

    private IEnumerator ActivateLinkedRoomAndRadiatorInspectionCamera(Room linkedRoom)
    {
        if (activeCamera == linkedRoom.GetComponentInChildren<Radiator>().InspectionCamera)
            yield break;

        if (activeCamera != overviewModeCamera)
        {
            ActivateOverviewMode();
            yield return new WaitForSeconds(cameraTranstionTime);
        }

        Floor linkedFloor = linkedRoom.GetComponentInParent<Floor>(true);
        if (linkedFloor != null)
        {
            if (linkedFloor.FloorType != floorManager.GetFirstActiveFloor().FloorType && floorManager.GetFirstActiveFloor() != floorManager.Floors.Last())
            {
                floorManager.DisableFloor(floorManager.GetFirstActiveFloor().FloorType);
            }

            if (linkedFloor.isActiveAndEnabled == false)
            {
                floorManager.EnableFloor(linkedFloor.FloorType);
            }
        }

        linkedRoom.GetComponentInChildren<Radiator>()?.SetAsActiveInspectionCamera();
    }
}
