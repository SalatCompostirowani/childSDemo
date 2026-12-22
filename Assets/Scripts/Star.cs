using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Star 
{
    public string starType;
    public string description;
    public int maxCapacity;
    public float resourcesPerSecond;
    public float currentResources;
    public Color color;


    public Star(Star other)
    {
        starType = other.starType;
        description = other.description;
        maxCapacity = other.maxCapacity;    
        resourcesPerSecond = other.resourcesPerSecond;  
        currentResources = 0;
        color = other.color;
    }
}
