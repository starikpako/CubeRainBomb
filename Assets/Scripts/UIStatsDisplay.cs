using UnityEngine;
using TMPro;

public abstract class UIStatsDisplay<T> : MonoBehaviour where T : MonoBehaviour, IStatsProvider
{
    [SerializeField] private T _provider;
    [SerializeField] private TextMeshProUGUI _statsText;
    [SerializeField] private string _titleName;

    private void OnEnable()
    {
        if (_provider != null) _provider.Changed += UpdateDisplay;
    }

    private void OnDisable()
    {
        if (_provider != null) _provider.Changed -= UpdateDisplay;
    }

    private void Start()
    {
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (_statsText == null || _provider == null)
        {
            return;
        }

        _statsText.text = $"{_titleName} STATS:\n" +
                          $"Total Spawned: {_provider.TotalSpawned}\n" +
                          $"Total Instantiated: {_provider.TotalCreated}\n" +
                          $"Active on Scene: {_provider.ActiveCount}";
    }
}