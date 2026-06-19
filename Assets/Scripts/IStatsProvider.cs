using System;

public interface IStatsProvider
{
    event Action Changed;
    int TotalSpawned { get; }
    int TotalCreated { get; }
    int ActiveCount { get; }
}