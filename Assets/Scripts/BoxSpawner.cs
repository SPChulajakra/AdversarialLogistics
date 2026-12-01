using UnityEngine;
using System.Collections;

public class BoxSpawner : MonoBehaviour
{
    [Header("Box Prefabs")]
    public GameObject redBoxPrefab;
    public GameObject blueBoxPrefab;
    public GameObject malformedBoxPrefab; // 📦 กล่องแปลกปลอม/ชำรุด ชิ้นที่ 3

    [Header("Spawn Settings")]
    public Transform spawnPoint;
    [Header("Experiment Settings")]
    [Tooltip("ON: spawn rate adapts to the agent's accuracy. OFF: constant spawn rate.")]
    public bool adversarialMode = true;
    public float fixedSpawnInterval = 2.5f;
    // ความถี่การปล่อยกล่อง (จะโดนปรับเปลี่ยนแบบพลวัตตามความตึงเครียด)
    private float currentSpawnInterval = 3.0f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            // 📊 ลอจิก AI ตัวป่วน: อ่านค่าความแม่นยำจาก ScoreManager เพื่อปรับระดับความตึงเครียด
            if (adversarialMode) AdjustDifficultyBasedOnAIAccuracy();
            else currentSpawnInterval = fixedSpawnInterval;

            // เสกกล่องพัสดุ
            SpawnPackage();

            // รอเวลาเจเนอเรตกล่องชิ้นถัดไป ตามความตึงมือปัจจุบัน
            yield return new WaitForSeconds(currentSpawnInterval);
        }
    }

    void SpawnPackage()
    {
        if (spawnPoint == null) return;

        // สุ่มเลือกว่าจะปล่อยกล่องประเภทไหน (แดง 40%, ฟ้า 40%, แปลกปลอม 20%)
        float rand = Random.Range(0f, 100f);
        GameObject boxToSpawn;

        if (rand <= 40f) boxToSpawn = redBoxPrefab;
        else if (rand <= 80f) boxToSpawn = blueBoxPrefab;
        else boxToSpawn = malformedBoxPrefab; // ส่งกล่องป่วนเข้าไปในระบบ!

        Instantiate(boxToSpawn, spawnPoint.position, spawnPoint.rotation);

        // แจ้งยอดรวมไปที่ Dashboard
        if (ScoreManager.Instance != null) ScoreManager.Instance.AddSpawnCount();
    }

    // 🥊 ฟังก์ชันคำนวณความตึงเครียดส่งไปโจมตี AI ตัวแยก
    void AdjustDifficultyBasedOnAIAccuracy()
    {
        if (ScoreManager.Instance == null) return;

        int totalProcessed = ScoreManager.Instance.correctSorted + ScoreManager.Instance.incorrectSorted;

        // ถ้าเพิ่งเริ่มเกม หรือยังปล่อยของไม่เยอะ ให้ใช้ความเร็วปกติ
        if (totalProcessed < 5)
        {
            currentSpawnInterval = 3.0f;
            return;
        }

        // คำนวณหาค่าความแม่นยำปัจจุบันจาก ScoreManager
        float accuracy = 0f;
        if (totalProcessed > 0)
        {
            accuracy = ((float)ScoreManager.Instance.correctSorted / totalProcessed) * 100f;
        }

        // 🔥 ถ้า AI แยกแยะแม่นยำมาก (Accuracy > 85%) -> ตัวป่วนจะเร่งความเร็วส่งกล่องรัวๆ ถี่ๆ เพื่อ Stress Test!
        if (accuracy >= 85f)
        {
            currentSpawnInterval = 1.2f; // ปล่อยถี่ยิบ
            Debug.Log("🔥 [Adversarial Trigger] AI แยกเก่งเกินไป! สปอนเนอร์เพิ่มความถี่เพื่อกดดันระบบ!");
        }
        // 📉 ถ้า AI เริ่มพลาด ความแม่นยำตกต่ำกว่า 70% -> ตัวป่วนจะผ่อนความเร็วลงเพื่อให้สายพานเคลียร์ขยะ
        else if (accuracy < 70f)
        {
            currentSpawnInterval = 4.0f; // ผ่อนความเร็วลงให้หายใจ
            Debug.Log("📉 [Adversarial Relax] AI เริ่มพัง สปอนเนอร์ผ่อนความเร็วลดโหลดสายพาน");
        }
        else
        {
            currentSpawnInterval = 2.5f; // สภาวะปานกลาง
        }
    }
}