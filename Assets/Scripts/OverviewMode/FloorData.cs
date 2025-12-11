using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FloorData
{
   public FloorType FloorType;
   [HideInInspector]
   public bool Active;
   public List<GameObject> FloorParts;
   public Vector3 CameraOffset;
}
