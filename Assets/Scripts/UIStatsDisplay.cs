using UnityEngine;
using TMPro;

public class UIStatsDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _statsText;

    private const string InfoFormat = "Cubes: {0} | Bombs: {1}";

    private void Update()
    {
        DisplayStats();
    }

    private void DisplayStats()
    {
        if (_statsText == null)
        {
            return;
        }

        int cubesCount = FindObjectsByType<Cube>(FindObjectsSortMode.None).Length;
        int bombsCount = FindObjectsByType<Bomb>(FindObjectsSortMode.None).Length;

        _statsText.text = string.Format(InfoFormat, cubesCount, bombsCount);
    }
}