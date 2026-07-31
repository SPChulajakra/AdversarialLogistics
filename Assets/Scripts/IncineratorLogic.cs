using UnityEngine;

public class IncineratorLogic : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"🔔 มีวัตถุชื่อ [{other.gameObject.name}] แปะ Tag ว่า [{other.gameObject.tag}] วิ่งเข้ามาชนเตาเผา!");
        // 🎯 ตรวจจับเฉพาะกล่องดำ (MalformedBox) ที่วิ่งเข้ามาในเครื่องทำลายขยะ
        if (other.CompareTag("MalformedBox") || other.gameObject.name.Contains("Black"))
        {
            // 🌟 รันแต้มความสำเร็จส่งไปที่ Dashboard ในช่อง Exception Cleared ทันที!
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.LogExceptionCleared();
            }

            // ทำลายกล่องทิ้งทันทีอย่างถูกต้องตามหลักวิศวกรรม
            Destroy(other.gameObject);
            Debug.Log("⚫ [Incinerator] กำจัดกล่องแปลกปลอมสำเร็จ! อัปเดตสถิติระบบเรียบร้อย");
        }
    }
}