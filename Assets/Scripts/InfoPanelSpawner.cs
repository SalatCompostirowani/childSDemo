using TMPro;
using UnityEngine;

public class InfoPanelSpawner : MonoBehaviour
{
    public static InfoPanelSpawner Instance { get; private set; }

    [SerializeField] private TMP_Text[] infoTexts;
    [SerializeField] private GameObject visualRoot; // панель усередині Canvas, яку вимикаємо

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (visualRoot != null)
            visualRoot.SetActive(false);
    }

    public void Show(string title, string description, int redRes, int blueRes, int greenRes)
    {
        SetText(title, description, redRes, blueRes, greenRes);
        if (visualRoot != null)
            visualRoot.SetActive(true);
    }

    public void Hide()
    {
        if (visualRoot != null)
            visualRoot.SetActive(false);
    }

    public void SetText(string title, string description, int redRes, int blueRes, int greenRes)
    {
        infoTexts[0].text = title;
        infoTexts[1].text = description;
        infoTexts[2].text = $"Red: {redRes} | Blue: {blueRes} | Green: {greenRes}";
    }
}