using UnityEngine;

public class SimpleGridSnapper : MonoBehaviour
{
    [Header("Grid Settings")]
    public float gridSize = 2.0f;

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // 🛠️ แก้ไข: แทนที่จะยิงมั่วๆ เราจะยิงทะลุตัวมันเอง (Ignore ตัวเอง)
        // บังคับให้เลเซอร์มองหาเฉพาะ "พื้น" ที่อยู่ข้างใต้เท่านั้น
        if (Physics.Raycast(ray, out hit, 100f))
        {
            // ดักบั๊ก: ถ้าเลเซอร์ดันวิ่งไปชนตัวเอง ให้ข้ามไป ไม่ต้องคำนวณตำแหน่ง
            if (hit.transform == this.transform) return;

            Vector3 mousePosition = hit.point;

            float snappedX = Mathf.Round(mousePosition.x / gridSize) * gridSize;
            float snappedZ = Mathf.Round(mousePosition.z / gridSize) * gridSize;

            // ล็อกแกน Y ให้ลอยอยู่เหนือพื้นเล็กน้อย (เช่น 0.5) เพื่อไม่ให้จมดิน
            transform.position = new Vector3(snappedX, 0.9f, snappedZ);
        }
    }
}