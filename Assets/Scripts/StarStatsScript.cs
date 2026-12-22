using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarStatsScript : MonoBehaviour
{
    [Header("Red||Blue||Green")]
    public string starType;
   private string description;
     

    private SpriteRenderer _spriteRenderer;
    private int maxCapacity;
    private float processingDelay = 1f;
    private float recoursesPerSecond = 1;
    private bool isFull = false;

    private GameObject infoPanel;

    Dictionary<string, float> resourcesCapacity = new Dictionary<string, float>();

    private void Start()
    {
        infoPanel = GameObject.Find("InfoPanel");
        _spriteRenderer = GetComponent<SpriteRenderer>();
        switch(starType)
        {
            case "Red":
                maxCapacity = 100;
                recoursesPerSecond = 6;
                _spriteRenderer.color = Color.red;
                description = "RED";
                break;

            case "Blue":
                maxCapacity = 140;
                recoursesPerSecond = 10;
                _spriteRenderer.color = Color.blue;
                description = "Blue";
                break;

            case "Green":
                maxCapacity = 180;
                recoursesPerSecond = 15;
                _spriteRenderer.color = Color.green;
                description = "Green";
                break;
        }

        resourcesCapacity.Add("Red", 0);
        resourcesCapacity.Add("Blue", 0);
        resourcesCapacity.Add("Green", 0);

        //Debug.Log($"RedRecProd = {resourcesCapacity["Red"]}; isFull = {isFull}");

        StartCoroutine(ProduceRecourse());
    }

    private void FixedUpdate()
    {
        isFull = resourcesCapacity["Red"] + resourcesCapacity["Blue"] + resourcesCapacity["Green"] >= maxCapacity;
    }

    private IEnumerator ProduceRecourse()
    {
        while(!isFull)
        {
            resourcesCapacity[starType] += recoursesPerSecond;
            //Debug.Log($"{starType} = {resourcesCapacity["Red"]}; isFull = {isFull}; and maxCapacity = {maxCapacity}");
            yield return new WaitForSeconds(processingDelay);
        }
        yield return StartCoroutine(FullAndAsleep());
    }

    private IEnumerator FullAndAsleep()
    {
        resourcesCapacity[starType] = maxCapacity;
        Debug.Log($"{starType} is FULL and ventToSleep! || {starType} recourses holding = {resourcesCapacity[starType]}");
        while (isFull)
        {
            yield return null;
        }
        yield return StartCoroutine(ProduceRecourse());
    }

    private void OnMouseEnter()
    {
        infoPanel = GameObject.Find("InfoPanel");
        InfoPanelSpawner _infoPanelScript = infoPanel.GetComponent<InfoPanelSpawner>();
        _infoPanelScript.SetText(starType, description, (int) resourcesCapacity["Red"], (int)resourcesCapacity["Blue"], (int)resourcesCapacity["Green"]);
        Debug.Log("active");
        infoPanel.SetActive(true);
    }

    /*private void OnMouseExit()
    {
        Debug.Log("INactive");
        infoPanel.SetActive(false);
    }*/
}
