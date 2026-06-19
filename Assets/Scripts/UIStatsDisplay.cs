using UnityEngine;
using TMPro;

public class UIStatsDisplay : MonoBehaviour
{
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private BombSpawner _bombSpawner;
    [SerializeField] private TextMeshProUGUI _statsText;

    private void OnEnable()
    {
        _cubeSpawner.Deactivated += UpdateDisplay;
        _bombSpawner.Deactivated += UpdateDisplay;
    }

    private void OnDisable()
    {
        _cubeSpawner.Deactivated -= UpdateDisplay;
        _bombSpawner.Deactivated -= UpdateDisplay;
    }

    private void Start()
    {
        UpdateDisplay();
    }

    private void UpdateDisplay(Vector3 position)
    {
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (_statsText == null || _cubeSpawner == null || _bombSpawner == null)
        {
            return;
        }

        var cubePool = _cubeSpawner.Pool;
        var bombPool = _bombSpawner.Pool;

        _statsText.text = $"CUBES STATS:\n" +
                          $"Total Spawned: {cubePool.TotalSpawned}\n" +
                          $"Total Instantiated: {cubePool.TotalCreated}\n" +
                          $"Active on Scene: {cubePool.ActiveCount}\n\n" +
                          $"BOMBS STATS:\n" +
                          $"Total Spawned: {bombPool.TotalSpawned}\n" +
                          $"Total Instantiated: {bombPool.TotalCreated}\n" +
                          $"Active on Scene: {bombPool.ActiveCount}";
    }
}