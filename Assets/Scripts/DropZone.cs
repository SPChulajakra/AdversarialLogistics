using UnityEngine;

public class DropZone : MonoBehaviour
{
    [Header("Zone Settings")]
    public string correctBoxTag;
    public SorterAgent targetAgent;

    void Start()
    {
        // ระบบ Auto-Wiring เชื่อมสายไฟหาตัวแม่อัตโนมัติ
        if (targetAgent == null)
        {
            targetAgent = transform.root.GetComponentInChildren<SorterAgent>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RedBox") || other.CompareTag("BlueBox"))
        {
            if (targetAgent != null)
            {
                if (other.CompareTag(correctBoxTag))
                {
                    targetAgent.AddReward(1.0f);

                    // 📊 ส่งแต้มบอก Dashboard ว่าคัดแยกถูก
                    if (ScoreManager.Instance != null) ScoreManager.Instance.LogSortResult(true);
                }
                else
                {
                    targetAgent.AddReward(-1.0f);

                    // 📊 ส่งแต้มบอก Dashboard ว่าคัดแยกผิด
                    if (ScoreManager.Instance != null) ScoreManager.Instance.LogSortResult(false);
                }
            }

            // 🌟 ปิดจบด้วยการทำลายกล่องทิ้ง 
            Destroy(other.gameObject);
        }
    }
}