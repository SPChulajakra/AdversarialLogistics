using UnityEngine;
using TMPro; // อย่าลืมใช้ TextMeshPro สำหรับหน้าจอ UI สากล

public class ScoreManager : MonoBehaviour
{
    // 👑 Singleton Instance เพื่อให้สคริปต์อื่นวิ่งมาส่งข้อมูลได้ง่ายจากทุกมุมโลก
    public static ScoreManager Instance;

    [Header("Statistical Data")]
    public int totalSpawned = 0;
    public int correctSorted = 0;
    public int incorrectSorted = 0;
    public int exceptionCleared = 0; // ตัวแปลใหม่ นับกล่องแปลก

    [Header("UI Text References (TextMeshPro)")]
    public TextMeshProUGUI totalSpawnedText;
    public TextMeshProUGUI correctText;
    public TextMeshProUGUI incorrectText;
    public TextMeshProUGUI accuracyText;
    public TextMeshProUGUI exceptionText; // 🌟 ช่อง Text UI ใหม่สำหรับแสดงผลกล่องชำรุด

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
    }

    // 📦 ฟังก์ชันที่ Spawner จะวิ่งมาบอกเมื่อมีการเสกกล่องใหม่เกิดบนโลก
    public void AddSpawnCount()
    {
        totalSpawned++;
        UpdateUI();
    }

    // 📥 ฟังก์ชันที่ตะกร้า DropZone จะวิ่งมาบอกเมื่อมีกล่องวิ่งเข้าตะกร้า
    public void LogSortResult(bool isCorrect)
    {
        if (isCorrect)
        {
            correctSorted++;
        }
        else
        {
            incorrectSorted++;
        }
        UpdateUI();
    }

    public void LogExceptionCleared()
    {
        exceptionCleared++;
        UpdateUI();
    }

    // 🧹 ฟังก์ชันสำหรับปุ่มรีเซ็ตฉาก: ล้างค่าสถิติกลับเป็นศูนย์เพื่อเริ่มนับใหม่
    public void ResetStats()
    {
        totalSpawned = 0;
        correctSorted = 0;
        incorrectSorted = 0;
        exceptionCleared = 0;
        UpdateUI();
    }

    // 🖥️ คำนวณเปอร์เซ็นต์คณิตศาสตร์และอัปเดตตัวเลขบนหน้าจอเกม
    void UpdateUI()
    {
        if (totalSpawnedText != null) totalSpawnedText.text = $"Total Spawned: {totalSpawned}";
        if (correctText != null) correctText.text = $"Correct: {correctSorted}";
        if (incorrectText != null) incorrectText.text = $"Incorrect: {incorrectSorted}";
        if (exceptionText != null) exceptionText.text = $"Exception Cleared: {exceptionCleared}";

        // คำนวณหาค่าเปอร์เซ็นต์ความแม่นยำ (ดักบั๊กหารด้วยศูนย์ไว้ก่อน)
        float accuracy = 0f;
        int totalProcessed = correctSorted + incorrectSorted;
        if (totalProcessed > 0)
        {
            accuracy = ((float)correctSorted / totalProcessed) * 100f;
        }

        if (accuracyText != null)
        {
            accuracyText.text = $"AI Accuracy: {accuracy:F1}%"; // แสดงทศนิยม 1 ตำแหน่ง เช่น 95.5%
        }
    }
}