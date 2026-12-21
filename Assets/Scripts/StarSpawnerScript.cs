using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class StarSpawnerScript : MonoBehaviour
{
    [SerializeField] private GameObject star;
    [SerializeField] private GameObject creature;

    [SerializeField] private int[] coordsForSpawn = new int[2];

    private void Start()
    {
        Invoke(nameof(FirstPattern), 0.1f);
    }

    private void FirstPattern()
    {
        Instantiate(creature, GameObject.Find("VoidTile 14 5").transform.position, Quaternion.identity);

        /* coordsForSpawn[0] = (int) Random.Range(5, 10); coordsForSpawn[1] = 8;
         Instantiate(stars[0], GameObject.Find($"VoidTile {coordsForSpawn[0]} {coordsForSpawn[1]}").transform.position, Quaternion.identity);
         coordsForSpawn[0] = (int)Random.Range(2, 5); coordsForSpawn[1] = 4;
         Instantiate(stars[1], GameObject.Find($"VoidTile {coordsForSpawn[0]} {coordsForSpawn[1]}").transform.position, Quaternion.identity);
         coordsForSpawn[0] = (int)Random.Range(6, 10); coordsForSpawn[1] = 4;
         Instantiate(stars[2], GameObject.Find($"VoidTile {coordsForSpawn[0]} {coordsForSpawn[1]}").transform.position, Quaternion.identity);*/

        coordsForSpawn[0] = (int)Random.Range(5, 10); coordsForSpawn[1] = 8;
        var starToSpawn = Instantiate(star, GameObject.Find($"VoidTile {coordsForSpawn[0]} {coordsForSpawn[1]}").transform.position, Quaternion.identity);
        starToSpawn.name = "RedStar";
        StarStatsScript starStat = starToSpawn.GetComponent<StarStatsScript>();
        starStat.starType = "Red";

        coordsForSpawn[0] = (int)Random.Range(2, 5); coordsForSpawn[1] = 4;
        starToSpawn = Instantiate(star, GameObject.Find($"VoidTile {coordsForSpawn[0]} {coordsForSpawn[1]}").transform.position, Quaternion.identity);
        starToSpawn.name = "BlueStar";
        starStat = starToSpawn.GetComponent<StarStatsScript>();
        starStat.starType = "Blue";

        coordsForSpawn[0] = (int)Random.Range(5, 10); coordsForSpawn[1] = 4;
        starToSpawn = Instantiate(star, GameObject.Find($"VoidTile {coordsForSpawn[0]} {coordsForSpawn[1]}").transform.position, Quaternion.identity);
        starToSpawn.name = "GreenStar";
        starStat = starToSpawn.GetComponent<StarStatsScript>();
        starStat.starType = "Green";
    }
}
