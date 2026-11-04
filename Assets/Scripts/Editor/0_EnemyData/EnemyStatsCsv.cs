using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 적 스탯 CSV 와 EnemyDataSO 사이를 변환하는 에디터 메뉴.
/// CSV 가 원본이고, 게임은 지금처럼 SO 를 읽는다.
/// </summary>
public static class EnemyStatsCsv
{
    private const string k_CsvPath = "Assets/EnemyData/EnemyStats.csv";
    private static readonly string[] k_Columns =
        { "ID", "BaseHp", "BaseDamage", "MoveSpeed", "AttackRange", "AttackCooldown", "BaseGold" };

    // Import 한 번에서 나온 문제 수
    private static int s_ProblemCount;
    // Import 한 번에서 바뀐 값
    private static readonly List<string> s_Changes = new List<string>();

    [MenuItem("Tools/Enemy Stats/Export CSV")]
    private static void Export()
    {
        if (File.Exists(k_CsvPath) && !EditorUtility.DisplayDialog(
                "Export CSV", "기존 CSV 를 현재 SO 값으로 덮어씁니다.\n엑셀에서 추가한 열도 사라집니다.", "덮어쓰기", "취소"))
        {
            return;
        }

        StringBuilder csv = new StringBuilder();
        csv.AppendLine(string.Join(",", k_Columns));

        // 이름순으로 정렬해서 다시 뽑아도 줄 순서가 같게 한다
        foreach (EnemyDataSO data in LoadAllEnemyData().Values.OrderBy(enemy => enemy.name))
        {
            csv.AppendLine(string.Join(",",
                data.name,
                ToCell(data.BaseHp),
                ToCell(data.BaseDamage),
                ToCell(data.MoveSpeed),
                ToCell(data.AttackRange),
                ToCell(data.AttackCooldown),
                data.BaseGold.ToString(CultureInfo.InvariantCulture)));
        }

        try
        {
            // BOM 을 넣어야 엑셀에서 한글 열이 깨지지 않는다
            File.WriteAllText(k_CsvPath, csv.ToString(), new UTF8Encoding(true));
        }
        catch (IOException e)
        {
            Debug.LogError($"[EnemyStatsCsv] CSV 를 저장하지 못했습니다. 엑셀에서 열려 있으면 닫아주세요 : {e.Message}");
            return;
        }

        AssetDatabase.ImportAsset(k_CsvPath);
        Debug.Log($"[EnemyStatsCsv] Export 완료 : {k_CsvPath}");
    }

    [MenuItem("Tools/Enemy Stats/Import CSV")]
    private static void Import()
    {
        s_ProblemCount = 0;
        s_Changes.Clear();

        string[] lines;
        try
        {
            lines = ReadLines();
        }
        catch (IOException e)
        {
            Debug.LogError($"[EnemyStatsCsv] CSV 를 읽지 못했습니다 : {e.Message}");
            return;
        }

        // 열 이름으로 찾으므로 순서를 바꾸거나 비고 열을 끼워 넣어도 된다
        string[] header = lines[0].Split(',');
        Dictionary<string, int> columns = new Dictionary<string, int>();
        for (int i = 0; i < header.Length; i++)
        {
            columns[header[i].Trim()] = i;
        }

        foreach (string column in k_Columns)
        {
            if (!columns.ContainsKey(column))
            {
                Debug.LogError($"[EnemyStatsCsv] 필수 열이 없습니다 : {column}");
                return;
            }
        }

        Dictionary<string, EnemyDataSO> enemies = LoadAllEnemyData();
        HashSet<string> importedIds = new HashSet<string>();
        int changedCount = 0;

        for (int row = 1; row < lines.Length; row++)
        {
            if (string.IsNullOrWhiteSpace(lines[row]))
            {
                continue;
            }

            string[] cells = lines[row].Split(',');
            if (cells.Length != header.Length)
            {
                // 셀 안의 쉼표로 칸이 밀리면 다른 열의 값이 들어가므로 행 전체를 건너뛴다
                LogProblem($"{row + 1}행 : 칸 수가 헤더와 다릅니다. 셀 안에 쉼표가 있는지 확인하세요");
                continue;
            }

            string id = cells[columns["ID"]].Trim();
            if (string.IsNullOrEmpty(id))
            {
                continue;
            }

            if (!enemies.TryGetValue(id, out EnemyDataSO data))
            {
                LogProblem($"{row + 1}행 : '{id}' 에셋이 없습니다. SO 를 먼저 만들어주세요");
                continue;
            }

            if (!importedIds.Add(id))
            {
                LogProblem($"{row + 1}행 : '{id}' 가 이미 위에 있어서 건너뜁니다");
                continue;
            }

            int rowChangedCount = 0;
            rowChangedCount += SetFloat(ref data.BaseHp, cells, columns, "BaseHp", id, row);
            rowChangedCount += SetFloat(ref data.BaseDamage, cells, columns, "BaseDamage", id, row);
            rowChangedCount += SetFloat(ref data.MoveSpeed, cells, columns, "MoveSpeed", id, row);
            rowChangedCount += SetFloat(ref data.AttackRange, cells, columns, "AttackRange", id, row);
            rowChangedCount += SetFloat(ref data.AttackCooldown, cells, columns, "AttackCooldown", id, row);
            rowChangedCount += SetInt(ref data.BaseGold, cells, columns, "BaseGold", id, row);

            // 값이 바뀐 에셋만 저장해서 나머지 에셋 파일은 건드리지 않는다
            if (rowChangedCount > 0)
            {
                EditorUtility.SetDirty(data);
                AssetDatabase.SaveAssetIfDirty(data);
            }
            changedCount += rowChangedCount;
        }

        foreach (string id in enemies.Keys)
        {
            if (!importedIds.Contains(id))
            {
                LogProblem($"CSV 에 없는 에셋입니다 : {id}");
            }
        }

        EnemyStatsPatchNote.Write(s_Changes);
        Debug.Log($"[EnemyStatsCsv] Import 완료 : 값 {changedCount}개 변경, 문제 {s_ProblemCount}건");
    }

    // 에셋 이름이 CSV 의 ID 가 된다
    private static Dictionary<string, EnemyDataSO> LoadAllEnemyData()
    {
        Dictionary<string, EnemyDataSO> enemies = new Dictionary<string, EnemyDataSO>();

        foreach (string guid in AssetDatabase.FindAssets("t:EnemyDataSO"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            EnemyDataSO data = AssetDatabase.LoadAssetAtPath<EnemyDataSO>(path);
            if (data == null)
            {
                continue;
            }

            if (!enemies.TryAdd(data.name, data))
            {
                LogProblem($"에셋 이름이 겹칩니다 : {path}");
            }
        }

        return enemies;
    }

    // 엑셀로 열어 둔 상태에서도 읽을 수 있게 쓰기 공유를 허용해서 연다
    private static string[] ReadLines()
    {
        using (FileStream stream = new FileStream(k_CsvPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        using (StreamReader reader = new StreamReader(stream))
        {
            return reader.ReadToEnd().Split('\n');
        }
    }

    // 값이 바뀌면 로그를 남기고 1, 아니면 0 을 반환
    private static int SetFloat(ref float field, string[] cells, Dictionary<string, int> columns,
                                string column, string id, int row)
    {
        string raw = cells[columns[column]].Trim();
        if (!float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float value)
            || !float.IsFinite(value) || value < 0f)
        {
            LogProblem($"{row + 1}행 {id}.{column} : '{raw}' 는 0 이상의 숫자가 아닙니다");
            return 0;
        }

        if (Mathf.Approximately(field, value))
        {
            return 0;
        }

        RecordChange($"{id}.{column} : {field} -> {value}");
        field = value;
        return 1;
    }

    private static int SetInt(ref int field, string[] cells, Dictionary<string, int> columns,
                              string column, string id, int row)
    {
        string raw = cells[columns[column]].Trim();
        if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) || value < 0)
        {
            LogProblem($"{row + 1}행 {id}.{column} : '{raw}' 는 0 이상의 정수가 아닙니다");
            return 0;
        }

        if (field == value)
        {
            return 0;
        }

        RecordChange($"{id}.{column} : {field} -> {value}");
        field = value;
        return 1;
    }

    private static string ToCell(float value) => value.ToString(CultureInfo.InvariantCulture);

    private static void LogProblem(string message)
    {
        s_ProblemCount++;
        Debug.LogError($"[EnemyStatsCsv] {message}");
    }

    private static void RecordChange(string change)
    {
        s_Changes.Add(change);
        Debug.Log($"[EnemyStatsCsv] {change}");
    }
}
