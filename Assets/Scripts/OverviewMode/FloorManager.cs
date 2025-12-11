using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FloorManager : MonoBehaviour
{
    public Action<FloorData> SwitchedFloorAction;
    public List<FloorData> Floors = new List<FloorData>();

    public void DisableFloor(FloorType floorType)
    {
        FloorData floorData = Floors.First(floor => floor.FloorType == floorType);
        
        SetFloorVisibility(floorType, false);

        floorData.Active = false;
        SwitchedFloorAction?.Invoke(GetFirstActiveFloor());
    }

    public void EnableFloor(FloorType floorType)
    {
        FloorData floorData = Floors.First(floor => floor.FloorType == floorType);

        SetFloorVisibility(floorType, true);

        floorData.Active = true;
        SwitchedFloorAction?.Invoke(GetFirstActiveFloor());
    }
    
    public void CycleFloor(FloorDirection direction)
    {
        if (Floors == null || Floors.Count < 2)
            return;
        
        FloorType previousFloor = GetFirstActiveFloor().FloorType;

        FloorType[] values = (FloorType[])System.Enum.GetValues(typeof(FloorType));
        int index = System.Array.IndexOf(values, previousFloor);

        FloorType floorToShow = FloorType.FirstFloor;
        int floorToShowIndex = index;

        // Using a for-loop to find the next valid floor
        for (int i = 0; i < values.Length; i++)
        {
            floorToShowIndex = (floorToShowIndex + -(int)direction + values.Length) % values.Length;
            floorToShow = (FloorType)floorToShowIndex;

            if (Floors.Exists(f => f.FloorType == floorToShow))
                break;
        }
        
        EnableFloor((FloorType)floorToShowIndex);
        DisableFloor(previousFloor);
        
        int newFloorIndex = Floors.FindIndex(f => f.FloorType == floorToShow);
        for (int i = 0; i < Floors.Count; i++)
        {
            bool show = i >= newFloorIndex;
            SetFloorVisibility(Floors[i].FloorType, show);
        }
    }

    public void SetFloorVisibility(FloorType floorType, bool active)
    {        
        FloorData floorData = Floors.First(floor => floor.FloorType == floorType);
        
        foreach (GameObject floorPart in floorData.FloorParts)
        {
            if (floorPart != null)
                floorPart.SetActive(active);
        }
    }

    public void EnableAllFloors()
    {
        foreach (FloorData floor in Floors)
        {
            EnableFloor(floor.FloorType);
        }
    }

    public void DisableAllFloors()
    {
        foreach (FloorData floor in Floors)
        {
            DisableFloor(floor.FloorType);
        }
    }

    public FloorData GetFirstActiveFloor()
    {
        return Floors.First(floor => floor.Active);
    }
}
