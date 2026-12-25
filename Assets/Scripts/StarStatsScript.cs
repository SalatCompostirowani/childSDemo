using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarStatsScript : MonoBehaviour
{
    /*
     * 
    [SerializeField] private TMP_Text[] infoTexts;

     * 
     * infoTexts[0].text = $"{name}";
        infoTexts[1].text = description;
        infoTexts[2].text = $"Red: {redRes} | blue{blueRes} | green:{greenRes}";
     */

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
                description = $"Stronger than blue star\n{recoursesPerSecond} RP {processingDelay} seconds";
                break;

            case "Blue":
                maxCapacity = 140;
                recoursesPerSecond = 10;
                _spriteRenderer.color = Color.blue;
                description = $"Stronger than green star, might be related to some moon project\n{recoursesPerSecond} RP {processingDelay} seconds";
                break;

            case "Green":
                maxCapacity = 180;
                recoursesPerSecond = 15;
                _spriteRenderer.color = Color.green;
                description = $"Isn't strong at all\n{recoursesPerSecond} RP {processingDelay} seconds";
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
        if (InfoPanelSpawner.Instance == null)
        {
            Debug.LogWarning("No infoPanelSpawner!", this);
            return;
        }

        InfoPanelSpawner.Instance.Show($"{starType} star", description, (int)resourcesCapacity["Red"], (int)resourcesCapacity["Blue"], (int)resourcesCapacity["Green"]);
    }

    private void OnMouseExit()
    {
        InfoPanelSpawner.Instance?.Hide();
    }
}
