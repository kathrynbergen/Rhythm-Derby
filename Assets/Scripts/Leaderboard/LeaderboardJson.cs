using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class LeaderboardJson
{
    private const string FileName = "leaderboard.json";

    [Serializable]
    public class Entry
    {
        public string playerName; // what is written in the input field
        public int highestCombo;
        public float accuracy;
    }

    [Serializable]
    private class LeaderboardData
    {
        public List<Entry> entries = new List<Entry>();
    }

    public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);
    
    public static void AddEntry(string playerName, int highestCombo, float accuracy)
    {
        if (string.IsNullOrEmpty(playerName))
        {
            Debug.Log("player name empty");
            return;
        }

        LeaderboardData leaderboardData = LoadLeaderboardData();
        leaderboardData.entries.Add(new Entry { playerName = playerName.Trim(), highestCombo = highestCombo, accuracy = accuracy }); //adds new player saved data entry

        leaderboardData.entries.Sort((left, right) => right.accuracy.CompareTo(left.accuracy)); // sorts by highest accuracy

        SaveLeaderboardData(leaderboardData);
    }

    /// returns saved entries in order
    public static List<Entry> ReadEntries()
    {
        return new List<Entry>(LoadLeaderboardData().entries);
    }

    private static LeaderboardData LoadLeaderboardData()
    {
        // check for no file exists/empty file/error in file etc. then return leaderboarddata
        if (!File.Exists(FilePath)) return new LeaderboardData();

        string json = File.ReadAllText(FilePath);
        if (string.IsNullOrWhiteSpace(json)) return new LeaderboardData();

        LeaderboardData leaderboardData = JsonUtility.FromJson<LeaderboardData>(json);
        if (leaderboardData == null || leaderboardData.entries == null) return new LeaderboardData();

        return leaderboardData;
    }

    private static void SaveLeaderboardData(LeaderboardData leaderboardData)
    {
        string directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory); 

        File.WriteAllText(FilePath, JsonUtility.ToJson(leaderboardData, true));
    }
}
