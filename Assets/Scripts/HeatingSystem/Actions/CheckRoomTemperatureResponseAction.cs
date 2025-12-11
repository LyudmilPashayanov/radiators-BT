using BlueTea.Core.ActionCategories;
using VirtualStudio.Actions;
using VirtualStudio.Models;

[Action("0.1.0", "Response check the temperature of rooms.")]
public class CheckRoomTemperatureResponseAction : Action
{
    public override string ActionCategory => new Interaction().Name;

    public bool Correct { get; set; }

    public override void Execute()
    {
        base.Execute();
        if (Correct)
        {
            HeatingSystem.OnSystemCorrect += OnSystemCorrect_Handler;
        }
        else
        {
            HeatingSystem.OnSystemIncorrect += OnSystemIncorrect_Handler;
        }
    }

    private void OnSystemCorrect_Handler()
    {
        HeatingSystem.OnSystemCorrect -= OnSystemCorrect_Handler;
        OnFinished();
    }

    private void OnSystemIncorrect_Handler()
    {
        HeatingSystem.OnSystemIncorrect -= OnSystemIncorrect_Handler;
        OnFinished();
    }
    
    public ActionPropertyInformation CorrectInfo() =>
        new ActionPropertyInformation()
        {
            Description = "Should this finish on a correct or incorrect temperature",
            DefaultValue = false,
            Type = ActionPropertyType.Boolean
        };
}