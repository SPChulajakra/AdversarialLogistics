using UnityEngine;

public class RTSCameraController : MonoBehaviour
{
    public float moveSpeed = 15f;     // ความเร็วในการเลื่อนกล้อง (WASD)
    public float zoomSpeed = 25f;     // ความเร็วในการซูม (ลูกกลิ้งเมาส์)
    public float minHeight = 5f;      // ระยะซูมเข้าใกล้สุด
    public float maxHeight = 40f;     // ระยะซูมถอยห่างสุด

    void Update()
    {
        // ⌨️ 1. เลื่อนกล้องตามการกดปุ่ม W A S D
        float horizontal = Input.GetAxis("Horizontal"); // ปุ่ม A, D
        float vertical = Input.GetAxis("Vertical");     // ปุ่ม W, S

        Vector3 moveDirection = new Vector3(horizontal, 0, vertical) * moveSpeed * Time.deltaTime;

        // เลื่อนไปตามทิศทางระนาบโลก
        transform.Translate(moveDirection, Space.World);

        // 🖱️ 2. ซูมเข้า-ออกตามการหมุนลูกกลิ้งเมาส์
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            Vector3 currentPos = transform.position;
            // ปรับความสูงแกน Y ตามแรงหมุนเมาส์
            currentPos.y -= scroll * zoomSpeed * 100f * Time.deltaTime;
            currentPos.y = Mathf.Clamp(currentPos.y, minHeight, maxHeight);

            transform.position = currentPos;
        }
    }
}