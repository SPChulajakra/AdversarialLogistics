using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{
    // ความเร็วของสายพาน ปรับแก้ได้ใน Unity Inspector
    public float speed = 2f;
    Rigidbody rBody;

    void Start()
    {
        // สั่งให้สายพานมีฟิสิกส์แบบ "ขยับได้แต่ไม่ตกตามแรงโน้มถ่วง"
        rBody = GetComponent<Rigidbody>();
        if (rBody != null)
        {
            rBody.isKinematic = true;
        }
    }

    // FixedUpdate ใช้สำหรับการคำนวณฟิสิกส์โดยเฉพาะ
    void FixedUpdate()
    {
        if (rBody != null)
        {
            // คำนวณตำแหน่งใหม่ โดยให้เลื่อนไปข้างหน้า (แกน Z ของตัวเอง)
            Vector3 pos = rBody.position;
            rBody.position += transform.forward * speed * Time.fixedDeltaTime;
            // ดึงสายพานกลับมาที่เดิมเพื่อสร้างภาพลวงตาว่ามันหมุนวน
            rBody.MovePosition(pos);
        }
    }
}