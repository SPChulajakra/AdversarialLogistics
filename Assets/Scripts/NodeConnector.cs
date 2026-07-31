using UnityEngine;

// สร้างตัวเลือก (Dropdown) ให้เราเลือกง่ายๆ ใน Inspector
public enum NodeType { Input, Output }

public class NodeConnector : MonoBehaviour
{
    public NodeType nodeType;

    // วาดวงกลมสีให้ดูง่าย: Input = น้ำเงิน, Output = แดง
    void OnDrawGizmos()
    {
        Gizmos.color = (nodeType == NodeType.Input) ? Color.blue : Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}