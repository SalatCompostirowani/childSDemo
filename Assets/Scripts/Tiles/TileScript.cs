using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileScript : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    [SerializeField] private int[] coordinates = new int[2];
    [SerializeField] private GameObject _highlight;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetCoordinates(int x, int y)
    {
        coordinates[0] = x; coordinates[1] = y;
    }

    public void SetColor(bool isOffset)
    {
        _spriteRenderer.color = isOffset ? new Color(0, 0, 0.1f) : new Color(0, 0, 0);
    }

    private void OnMouseEnter()
    {
        Debug.Log("Enter");
        _spriteRenderer.sortingOrder = 2;
        SpriteRenderer _childRenderer = transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>();
        _childRenderer.sortingOrder = 1;
        _highlight.SetActive(true);
    }
    private void OnMouseExit()
    {
        Debug.Log("Exit");
        _spriteRenderer.sortingOrder = 0;
        SpriteRenderer _childRenderer = transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>();
        _childRenderer.sortingOrder = -1;
        _highlight.SetActive(false);
    }
}
