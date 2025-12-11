using BlueTea.Core.Interactables;

[System.Serializable]
public class RadiatorPart : Interactable
{
    public override void OnClick()
    {
        base.OnClick();
        //GetComponentInParent<RadiatorPart>(true)?.OnClick();
    }
}
