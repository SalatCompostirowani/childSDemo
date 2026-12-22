using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class InfoPanelSpawner : MonoBehaviour
{
    [SerializeField] private TMP_Text[] infoTexts;

    public void SetText(string name, string description, int redRes, int blueRes,int greenRes)
    {
        infoTexts[0].text = $"{name}";
        infoTexts[1].text = description;
        infoTexts[2].text = $"Red: {redRes} | blue{blueRes} | green:{greenRes}";
        //infoTexts[3].text = secRes.ToString();
    }
}
