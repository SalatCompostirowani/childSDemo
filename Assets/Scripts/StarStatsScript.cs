using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarStatsScript : MonoBehaviour
{
    [Header("Red||Blue||Green")]
    
    [SerializeField] private string[] descriptions;


    [System.Serializable]
   public class Star
    {
        public int starType;
        public string description;
        public int maxCapacity;
        public float resourcesPerSecond;
        public float currentResources;
        public Color color;
       

    }
    [SerializeField] private Star[] stars = new Star[2];
    


    private SpriteRenderer _spriteRenderer;
    private float processingDelay = 1f;
    private bool isFull = false;

    private GameObject infoPanel;

    Dictionary<int, float> resourcesCapacity = new Dictionary<int, float>();

    private void Start()
    {

        infoPanel = GameObject.Find("InfoPanel");
        _spriteRenderer = GetComponent<SpriteRenderer>();
        for(int i = 0; i < stars.Length;i++)
        {
            _spriteRenderer.color = stars[i].color; 
        }
       


        //Debug.Log($"RedRecProd = {resourcesCapacity["Red"]}; isFull = {isFull}");

        StartCoroutine(ProduceRecourse());
    }

    private void FixedUpdate()
    {
        isFull = resourcesCapacity[1] + resourcesCapacity[2] + resourcesCapacity[3] >= maxCapacity;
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
        _infoPanelScript.SetText(starType, descriptions[starType], (int) resourcesCapacity[starType], 0);
        Debug.Log("active");
        infoPanel.SetActive(true);
    }

    /*private void OnMouseExit()
    {
        Debug.Log("INactive");
        infoPanel.SetActive(false);
    }*/
}
