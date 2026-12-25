using System.Collections.Generic;
using UnityEngine;

public class ConnectorScript : MonoBehaviour
{
    private LineRenderer _lineRenderer;
    public List<GameObject> points = new List<GameObject>();

    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
    }

    public void AddPoint(GameObject point)
    {
        if (points.Count > 0 && points[^1] == point)
            return;

        points.Add(point);

        if (points.Count % 2 == 0)
            SetUpLine();
    }

    public void SetUpLine()
    {
        _lineRenderer.positionCount = points.Count;
        for (int i = 0; i < points.Count; i++)
        {
            _lineRenderer.SetPosition(i, points[i].transform.position);
        }

        TurnOffOutline();
        //points.Clear();
    }

    private void TurnOffOutline()
    {
        for (int i = 0; i < points.Count; i++)
        {
            if (points[i] == null) continue;

            if (points[i].TryGetComponent(out StarChooser starChooser))
                starChooser.Unchoose();
        }
    }
}