using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarChooser : MonoBehaviour
{
    private ConnectorScript _connectorScript;
    //private bool isChosen = false;
    [SerializeField] private GameObject outline;

    private void Start()
    {
        _connectorScript = GameObject.Find("LineRenderer").GetComponent<ConnectorScript>();
    }

    private void OnMouseDown()
    {
        if (_connectorScript == null) return;

        if (outline != null)
            outline.SetActive(true);

        _connectorScript.AddPoint(gameObject);
    }

    public void Unchoose()
    {
        if (outline != null)
            outline.SetActive(false);
    }
}