using TMPro;
using UnityEngine;

public abstract class UIStatsDisplay<T> : MonoBehaviour where T : MonoBehaviour, IStatsProvider
{
    [SerializeField] private T _spawner;
    [SerializeField] private TMP_Text _text;
    [SerializeField] private string _title;

    private void OnEnable()
    {
        _spawner.Changed += OnChanged;
        OnChanged();
    }

    private void OnDisable()
    {
        _spawner.Changed -= OnChanged;
    }

    private void OnChanged()
    {
        _text.text = $"{_title}\nTotal Spawned: {_spawner.TotalSpawned}\nTotal Instantiated: {_spawner.TotalCreated}\nActive on Scene: {_spawner.ActiveCount}";
    }

    private void OnValidate()
    {
        if (_spawner == null)
        {
            Debug.LogError($"{nameof(_spawner)} is not assigned!", this);
        }

        if (_text == null)
        {
            Debug.LogError($"{nameof(_text)} is not assigned!", this);
        }
    }
}