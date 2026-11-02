using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class EnemyStatsPatchNote
{
    // 프로젝트 루트 기준.  Assets 밖이라 Project 창에는 보이지 않는다
    private const string k_FolderPath = "PatchNotes";

    [MenuItem("Tools/Enemy Stats/Open Patch Notes")]
    private static void OpenFolder()
    {
        Directory.CreateDirectory(k_FolderPath);
        EditorUtility.RevealInFinder(k_FolderPath);
    }

    public static void Write(List<string> changes)
    {
        if (changes.Count == 0)
        {
            return;
        }

        DateTime now = DateTime.Now;
        string date = now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        string time = now.ToString("HH:mm", CultureInfo.InvariantCulture);
        string path = Path.Combine(k_FolderPath, $"EnemyStats_{date}.md");

        StringBuilder note = new StringBuilder();
        note.AppendLine($"## {time}");
        note.AppendLine();
        foreach(var change in changes)
        {
            note.AppendLine($"- {change}");
        }
        note.AppendLine();

        try
        {
            Directory.CreateDirectory(k_FolderPath);
            File.AppendAllText(path, note.ToString());
        }
        catch (IOException e)
        {
            Debug.LogError($"[EnemyStatsPatchNote] 패치 노트를 저장하지 못했습니다 : {e.Message}");
            return;
        }

        Debug.Log($"[EnemyStatsPatchNote] 기록 완료 : {path}");
    }
}