using BlueTea.Core.Services;
using Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using VirtualStudio.Actions;
using VirtualStudio.Models;

[Action("0.1.0", "Disable or enable game input by the user")]
public class ToggleGameplayInteractionAction : Action
{
    public bool AllowGameInteraction { get; set; }

    public override void Execute()
    {
        base.Execute();

        ToggleUIToolkitInput();
        TogglePlayerInputs();
        ToggleCinemachineInputs();

        InputService.Instance.SetGameplayInputState(AllowGameInteraction);

        OnFinished();
    }

    private void ToggleUIToolkitInput()
    {
        PanelEventHandler panelEventHandler = Object.FindAnyObjectByType<PanelEventHandler>();

        if (panelEventHandler != null)
            panelEventHandler.enabled = AllowGameInteraction;
    }

    private void TogglePlayerInputs()
    {
        PlayerInput[] playerInputs = Object.FindObjectsByType<PlayerInput>(FindObjectsSortMode.None);

        if (playerInputs == null)
            return;

        foreach (PlayerInput playerInput in playerInputs)
        {
            playerInput.enabled = AllowGameInteraction;
        }
    }

    private void ToggleCinemachineInputs()
    {
        CinemachineInputProvider[] cinemachineInputProviders = Object.FindObjectsByType<CinemachineInputProvider>(FindObjectsSortMode.None);

        if (cinemachineInputProviders == null)
            return;

        foreach (CinemachineInputProvider cinemachineInputProvider in cinemachineInputProviders)
        {
            cinemachineInputProvider.enabled = AllowGameInteraction;
        }
    }
    
    public ActionPropertyInformation AllowGameInteractionInfo() =>
        new ActionPropertyInformation
        {
            Description = "Should gameplay interactions work?",
            DefaultValue = true,
            Type = ActionPropertyType.Boolean
        };
}
