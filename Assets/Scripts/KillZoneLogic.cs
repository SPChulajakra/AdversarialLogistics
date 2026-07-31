using UnityEngine;

public class KillZoneLogic : MonoBehaviour
{
    [Header("Target AI Agent Reference")]
    public SorterAgent targetAgent; // สำหรับหักแต้ม AI ถ้าของดีร่วง

    private void OnTriggerEnter(Collider other)
    {
        // 🔴 🔵 ถ้ากล่องแดงหรือฟ้าหล่นพื้น = AI พลาด หรือผู้เล่นวางสายพานไม่ดี (หักคะแนน)
        if (other.CompareTag("RedBox") || other.CompareTag("BlueBox"))
        {
            if (targetAgent != null)
            {
                targetAgent.AddReward(-1.0f);
            }

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.LogSortResult(false); // นับเป็น Incorrect
            }

            Destroy(other.gameObject);
        }
        // ⚫ ถ้ากล่องดำหลุดร่วงหล่นพื้นเฉยๆ (ในกรณีที่คนเล่นไม่มีเครื่องทำลายดัก)
        else if (other.CompareTag("MalformedBox") || other.gameObject.name.Contains("Black"))
        {
            // ทำลายทิ้งเงียบๆ ไม่หักคะแนน AI และไม่นับเป็นความสำเร็จ (เพราะตกพื้น)
            Destroy(other.gameObject);
        }
    }
}