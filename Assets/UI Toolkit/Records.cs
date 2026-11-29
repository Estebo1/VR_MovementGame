using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class RecordEntry
{
    public string playerName;
    public float timeSeconds;
}

[Serializable]
public class RecordsWrapper
{
    public List<RecordEntry> entries = new List<RecordEntry>();
}

public static class RecordsManager
{
    private const string SaveKey = "VRRunner_Top10Records";
    private const int MaxRecords = 10;

    public static void AddRecord(string playerName, float timeSeconds)
    {
        List<RecordEntry> records = GetRecords();

        records.Add(new RecordEntry
        {
            playerName = string.IsNullOrWhiteSpace(playerName) ? "Runner" : playerName,
            timeSeconds = timeSeconds
        });

        records = records
            .OrderBy(r => r.timeSeconds)
            .Take(MaxRecords)
            .ToList();

        RecordsWrapper wrapper = new RecordsWrapper { entries = records };
        string json = JsonUtility.ToJson(wrapper);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public static List<RecordEntry> GetRecords()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
            return new List<RecordEntry>();

        string json = PlayerPrefs.GetString(SaveKey);
        RecordsWrapper wrapper = JsonUtility.FromJson<RecordsWrapper>(json);

        return wrapper != null && wrapper.entries != null
            ? wrapper.entries
            : new List<RecordEntry>();
    }

    public static string FormatTime(float timeSeconds)
    {
        TimeSpan t = TimeSpan.FromSeconds(timeSeconds);
        return $"{t.Minutes:D2}:{t.Seconds:D2}.{t.Milliseconds / 10:D2}";
    }
}