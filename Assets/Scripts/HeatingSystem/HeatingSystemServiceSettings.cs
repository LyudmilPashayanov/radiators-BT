using System.Collections.Generic;
using System.Linq;
using BlueTea.Core.Services;
using UnityEngine;

namespace HeatingSystemSettings
{
    public class HeatingSystemServiceSettings : ServiceSettings
    {
        [System.Serializable]
        public struct RadiatorTemplate
        {
            public RadiatorPart UpperLeftPart;
            public RadiatorPart UpperRightPart;
            public RadiatorPart LowerLeftPart;
            public RadiatorPart LowerRightPart;
        }

        public RadiatorTemplate StaticallyBalancedRadiatorTemplate;
        public RadiatorTemplate DynamicallyBalancedRadiatorTemplate;

        public List<RadiatorPart> DynamicRadiatorParts;
        public List<RadiatorPart> StaticRadiatorParts;
        public List<RadiatorPart> HybridRadiatorParts;

        public Gradient TemperatureGradient;

        public RadiatorPart FindRadiatorPartWithName(string partName)
        {
            return partName == "None" ? null : AllRadiatorParts().First(radiatorPart => radiatorPart.name == partName);
        }

        public List<string> AllRadiatorPartsNames()
        {
            List<string> allRadiatorParts = new List<string>();
            allRadiatorParts.AddRange(AllRadiatorParts().Select(radiatorPart => radiatorPart.name).ToList());
            return allRadiatorParts;
        }

        public List<RadiatorPart> AllRadiatorParts()
        {
            List<RadiatorPart> allRadiatorParts = new List<RadiatorPart>();
            allRadiatorParts.AddRange(DynamicRadiatorParts);
            allRadiatorParts.AddRange(StaticRadiatorParts);
            allRadiatorParts.AddRange(HybridRadiatorParts);
            return allRadiatorParts;
        }
    }
}