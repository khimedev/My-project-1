using System;
using System.Collections.Generic;
using UnityEngine;

public class PointsData : MonoBehaviour
{
    [SerializeField]private List<int> next_points;
    [SerializeField]private int pointID;
    public bool IsReserved { get; set; }
    public int ReservedBy { get; set; }
    
    public bool IsOccupied { get; set; }
    public int OccupiedBy { get; set; }

    private void Awake()
    {
        IsReserved = false;
        ReservedBy = -1;
    }

    public List<int> GetNextPoints()
    {
        return this.next_points;
    }

    public int GetWaypointID()
    {
        return this.pointID;
    }
}
