using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class InfoPanelSpawner : MonoBehaviour
{
    [SerializeField] private TMP_Text[] infoTexts;

    public void SetText(string name, string description, int res, int secRes)
    {
        infoTexts[0].text = $"{name}";
        infoTexts[1].text = description;
        infoTexts[2].text = res.ToString();
        infoTexts[3].text = secRes.ToString();
    }
}
