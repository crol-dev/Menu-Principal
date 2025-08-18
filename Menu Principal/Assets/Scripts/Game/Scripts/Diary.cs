using System.Collections.Generic;
using UnityEngine;

public class Diary : MonoBehaviour
{
    private List<string> entries = new List<string>();

    public void AddEntry(string roomName, string observation)
    {
        entries.Add($"[{roomName}] {observation}");
    }

    public string GetCurrentEntry()
    {
        if (entries.Count == 0)
        {
            return "O diário está vazio. Explore mais salas para preenchê-lo.";
        }

        string fullDiary = "=== Diário ===\n";
        foreach (string entry in entries)
        {
            fullDiary += entry + "\n";
        }

        return fullDiary;
    }

    public bool IsEntryWrittenForRoom(string roomName)
    {
        return entries.Exists(e => e.StartsWith($"[{roomName}]"));
    }
}