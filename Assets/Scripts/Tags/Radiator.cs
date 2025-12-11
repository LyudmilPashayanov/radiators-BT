using BlueTea.Core.Tags;
using UnityEngine;

namespace BlueTea.WijTechniek.Tags
{
    public class Radiator : ITag
    {
        public bool Validate(TagComponent tagComponent)
        {
            bool hasRadiator = tagComponent.GetComponentInChildren<global::Radiator>();

            if (hasRadiator == false)
            {
                hasRadiator = tagComponent.GetComponentInChildren<RadiatorPart>();
            }
        
            return hasRadiator;
        }
    
        public string ValidationErrorMessage()
        {
            return $"Cannot enable the {nameof(Radiator)} tag because the interactable has no Radiator class attached to it";
        }
    }
}