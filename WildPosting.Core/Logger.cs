using System;
using System.Collections.Generic;
using System.IO;

namespace WildPosting.Core;

/// <summary>
/// Mimic the PowerShell log format for diagnostic and result logging.
/// </summary>
public class Logger
{
    private readonly List<string> _logLines = new();
    private readonly string _logFilePath;

    public Logger(string logFilePath)
    {
        _logFilePath = logFilePath;
    }

    public void LogMoved(string fileName, string? gps, string? street, int distanceFeet, int limitFeet, string? runnerUp, string? runnerUpDistance, bool isOverride)
    {
        var msg = $"[MOVED]   {fileName} {gps} -> [{street}] {distanceFeet} ft (limit {limitFeet} ft{(isOverride ? " [override]" : "")}); runner-up {runnerUp} {runnerUpDistance}";
        _logLines.Add(msg);
    }

    public void LogCluster(string fileName, string? gps, string? street, int neighborCount)
    {
        var msg = $"[CLUSTER] {fileName} {gps} -> [{street}] via timestamp cluster (matched {neighborCount} neighbor(s) within +/-90s)";
        _logLines.Add(msg);
    }

    public void LogManual(string fileName, string? gps, string? street, int distanceFeet, int limitFeet, string? runnerUp, string? runnerUpDistance)
    {
        var msg = $"[MANUAL]  {fileName} {gps} -> Closest [{street}] {distanceFeet} ft (limit {limitFeet} ft); runner-up {runnerUp} {runnerUpDistance}";
        _logLines.Add(msg);
    }

    public void LogError(string fileName, string errorMessage)
    {
        var msg = $"[ERROR]   {fileName} {errorMessage}";
        _logLines.Add(msg);
    }

    public void LogNoGps(string fileName)
    {
        var msg = $"[MANUAL]  {fileName} -> No GPS metadata in file.";
        _logLines.Add(msg);
    }

    public void LogRadius(string street, int radiusFeet)
    {
        var msg = $"[RADIUS]  [{street}] override = {radiusFeet} ft";
        _logLines.Add(msg);
    }

    public void LogSummary(int total, int moved, int clustered, int manual, int errors)
    {
        var msg = $"[SUMMARY] Total: {total} | GPS-moved: {moved} | Cluster-moved: {clustered} | Manual: {manual} | Errors: {errors}";
        _logLines.Add(msg);
    }

    /// <summary>
    /// Write all log lines to file and return as list.
    /// </summary>
    public List<string> FlushToFile()
    {
        File.WriteAllLines(_logFilePath, _logLines);
        return _logLines;
    }

    public List<string> GetLines() => new(_logLines);
}
