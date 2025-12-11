using BlueTea.Core.Tags;
using UnityEngine;

namespace BlueTea.WijTechniek.Tags
{
    public class Room : ITag
    {    
        public bool Validate(TagComponent tagComponent)
        {
            bool hasRoom = tagComponent.GetComponentInChildren<global::Room>();

            return hasRoom;
        }
    
        public string ValidationErrorMessage()
        {
            return $"Cannot enable the {nameof(Room)} tag because the interactable has no room class attached to it";
        }
    }
}