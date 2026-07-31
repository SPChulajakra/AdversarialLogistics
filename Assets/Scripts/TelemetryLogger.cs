using UnityEngine;
using System.IO;
using System.Text;

/// <summary>
/// TelemetryLogger.cs
/// แก้ปัญหา "ไม่มี TensorBoard Log" — ติดสคริปต์นี้ไว้ที่ ScoreManager GameObject
/// จะเขียนไฟล์ CSV ทุก ๆ N วินาที บันทึก Cumulative Correct/Incorrect, Accuracy,
/// จำนวนกล่อง, และ Exception Cleared ตามเวลา (Time Series)
/// นำไฟล์ที่ได้ (telemetry_log.csv) ไปเปิดใน Excel เพื่อพล็อตกราฟ
/// Accuracy over Time / Correct vs Incorrect over Time ใส่เล่มแทนกราฟ TensorBoard
/// </summary>
public class TelemetryLogger : MonoBehaviour
{
    [Header("Logging Settings")]
    public float logIntervalSeconds = 2.0f;
    public string fileName = "telemetry_log.csv";

    private float timer = 0f;
    private string filePath;
    private StringBuilder buffer = new StringBuilder();
    private float elapsedTime = 0f;

    // เก็บค่าตอน frame ก่อนหน้า เพื่อคำนวณ "เหตุการณ์ต่อวินาที" (event rate)
    private int lastCorrect = 0;
    private int lastIncorrect = 0;

    void Start()
    {
        filePath = Path.Combine(Application.persistentDataPath, fileName);

        // เขียน Header ครั้งแรก (ถ้าไฟล์ยังไม่มี)
        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath,
                "Timestamp_s,TotalSpawned,Correct,Incorrect,ExceptionCleared," +
                "Accuracy_Percent,CorrectDelta,IncorrectDelta\n");
        }

        Debug.Log($"📊 [TelemetryLogger] บันทึกไฟล์ที่: {filePath}");
    }

    void Update()
    {
        timer += Time.deltaTime;
        elapsedTime += Time.deltaTime;

        if (timer >= logIntervalSeconds)
        {
            timer = 0f;
            LogSnapshot();
        }
    }

    void LogSnapshot()
    {
        if (ScoreManager.Instance == null) return;

        var sm = ScoreManager.Instance;
        int totalProcessed = sm.correctSorted + sm.incorrectSorted;
        float accuracy = totalProcessed > 0
            ? ((float)sm.correctSorted / totalProcessed) * 100f
            : 0f;

        int correctDelta = sm.correctSorted - lastCorrect;
        int incorrectDelta = sm.incorrectSorted - lastIncorrect;
        lastCorrect = sm.correctSorted;
        lastIncorrect = sm.incorrectSorted;

        string line = string.Format(
            "{0:F2},{1},{2},{3},{4},{5:F2},{6},{7}\n",
            elapsedTime,
            sm.totalSpawned,
            sm.correctSorted,
            sm.incorrectSorted,
            sm.exceptionCleared,
            accuracy,
            correctDelta,
            incorrectDelta
        );

        File.AppendAllText(filePath, line);
    }

    // เรียกจากปุ่ม UI หรือ Console ถ้าต้องการ flush/เปิดโฟลเดอร์ทันที
    public void OpenLogFolder()
    {
        Application.OpenURL("file://" + Application.persistentDataPath);
    }
}
