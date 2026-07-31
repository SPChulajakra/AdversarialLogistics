using UnityEngine;
using System.Collections.Generic; // 🌟 เพิ่มสำหรับใช้งาน Dictionary ในการเก็บค่าวัสดุดั้งเดิม (Material Caching)

public class PlacementManager : MonoBehaviour
{
    [Header("Registered Prefabs")]
    public GameObject straightBeltPrefab;
    public GameObject yJunctionPrefab;
    public GameObject spawnerNodePrefab;
    public GameObject incineratorPrefab; // 🌟 ช่องสำหรับรับ Prefab เครื่องกำจัดกล่องดำ

    [Header("Feedback Materials")]
    public Material validMaterial;
    public Material invalidMaterial;

    private GameObject currentPlacingObject = null;
    private float currentRotation = 0f;
    private bool isStraightBelt = false;
    private MeshRenderer[] childRenderers;

    // 🌟 เพิ่มตัวแปร Dictionary สำหรับบันทึก Material ดั้งเดิม เพื่อแก้ปัญหาบั๊กสีเขียว/แดง Preview ค้างหลังวางวัตถุ
    private Dictionary<MeshRenderer, Material> originalMaterials = new Dictionary<MeshRenderer, Material>();

    [Header("Bulldozer Settings")]
    public bool isDeleteMode = false;

    void Update()
    {
        // 🚨 [โหมดที่ 1]: โหมดทุบทำลาย (Delete Mode)
        if (isDeleteMode)
        {
            if (currentPlacingObject != null) Destroy(currentPlacingObject);

            if (Input.GetMouseButtonDown(0))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit, 100f))
                {
                    Transform objectToDestroy = hit.transform.root;
                    if (objectToDestroy.gameObject != this.gameObject &&
                        !objectToDestroy.CompareTag("MainCamera") &&
                        objectToDestroy.name != "Plane")
                    {
                        Destroy(objectToDestroy.gameObject);
                    }
                }
            }
            return;
        }

        // 🏗️ [โหมดที่ 2]: โหมดวางบล็อกตามปกติ (Placement Mode)
        if (currentPlacingObject != null)
        {
            // 🔄 ปรับปรุงระบบหมุน: กด R หมุนตามเข็ม / กด Shift + R หมุนทวนเข็มกลับด้าน!
            if (Input.GetKeyDown(KeyCode.R))
            {
                float rotateStep = isStraightBelt ? 45f : 90f;

                // 🛠️ เช็คว่าถ้าผู้เล่นกดปุ่ม Shift ค้างไว้ ให้ปรับค่าติดลบเพื่อหมุนกลับทิศทางทันที
                if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                {
                    currentRotation -= rotateStep;
                }
                else
                {
                    currentRotation += rotateStep;
                }

                // ควบคุมองศาให้อยู่ในช่วง 0 - 360f
                if (currentRotation >= 360f) currentRotation -= 360f;
                if (currentRotation < 0f) currentRotation += 360f;

                currentPlacingObject.transform.rotation = Quaternion.Euler(0, currentRotation, 0);
            }

            if (Input.GetMouseButtonDown(1))
            {
                Destroy(currentPlacingObject);
                currentPlacingObject = null;
                return;
            }

            bool canPlace = CheckIfPlacementValid();
            SetObjectColor(canPlace ? validMaterial : invalidMaterial);

            if (Input.GetMouseButtonDown(0) && canPlace)
            {
                if (currentPlacingObject.TryGetComponent<SimpleGridSnapper>(out SimpleGridSnapper snapper))
                {
                    snapper.enabled = false;
                }

                ResetObjectColor(); // 🌟 คืนค่าสีดั้งเดิมให้วัตถุอย่างถูกต้องก่อนวางลื่นไหล
                currentPlacingObject = null;
                currentRotation = 0f;
            }
        }
    }

    bool CheckIfPlacementValid()
    {
        NodeConnector[] myNodes = currentPlacingObject.GetComponentsInChildren<NodeConnector>();
        if (myNodes.Length == 0) return true;

        NodeConnector[] allNodesInScene = FindObjectsByType<NodeConnector>(FindObjectsSortMode.None);

        int placedNodesCount = 0;
        foreach (var node in allNodesInScene)
        {
            if (node.transform.root != currentPlacingObject.transform.root) placedNodesCount++;
        }

        if (placedNodesCount == 0) return true;

        float snapDistance = 1.5f;
        foreach (var myNode in myNodes)
        {
            foreach (var placedNode in allNodesInScene)
            {
                if (placedNode.transform.root == currentPlacingObject.transform.root) continue;

                float distance = Vector3.Distance(myNode.transform.position, placedNode.transform.position);

                if (distance <= snapDistance)
                {
                    if (myNode.nodeType != placedNode.nodeType) return true;
                }
            }
        }
        return false;
    }

    // 🌟 [ปรับปรุงใหม่]: บันทึกพอยเตอร์และ Material ดั้งเดิมไว้ใน Dictionary ก่อนสลับเปลี่ยนเป็นสี Preview (เขียว/แดง)
    void SetObjectColor(Material targetMat)
    {
        if (childRenderers == null)
        {
            childRenderers = currentPlacingObject.GetComponentsInChildren<MeshRenderer>();
            originalMaterials.Clear();
            foreach (var renderer in childRenderers)
            {
                // เก็บวัสดุดั้งเดิมไว้ก่อนจะเปลี่ยนเป็นสี Preview
                originalMaterials[renderer] = renderer.sharedMaterial;
            }
        }
        foreach (var renderer in childRenderers) { renderer.material = targetMat; }
    }

    // 🌟 [ปรับปรุงใหม่ - แก้บั๊กสีเขียวค้าง]: วนลูปคืนค่าวัสดุดั้งเดิมจาก Dictionary กลับสู่โมเดลให้ครบทุกชิ้นก่อนล้าง Cache
    void ResetObjectColor()
    {
        if (childRenderers != null)
        {
            foreach (var renderer in childRenderers)
            {
                if (renderer != null && originalMaterials.TryGetValue(renderer, out Material originalMat))
                {
                    renderer.material = originalMat;
                }
            }
        }
        childRenderers = null;
    }

    public void SelectItemToPlace(int itemIndex)
    {
        isDeleteMode = false;
        if (currentPlacingObject != null) Destroy(currentPlacingObject);

        GameObject selectedPrefab = null;
        isStraightBelt = (itemIndex == 1); // ถ้าเป็นสายพานตรงให้หมุนทีละ 45 องศา

        if (itemIndex == 1) selectedPrefab = straightBeltPrefab;
        else if (itemIndex == 2) selectedPrefab = yJunctionPrefab;
        else if (itemIndex == 3) selectedPrefab = spawnerNodePrefab;
        else if (itemIndex == 4) selectedPrefab = incineratorPrefab; // ดักลอจิกถ้ากดเลือกเบอร์ 4 ให้สร้างเตาเผาขยะ

        if (selectedPrefab != null)
        {
            currentPlacingObject = Instantiate(selectedPrefab);
            currentRotation = 0f;
            childRenderers = null;
            if (currentPlacingObject.TryGetComponent<SimpleGridSnapper>(out SimpleGridSnapper snapper)) { snapper.enabled = true; }
        }
    }

    // ฟังก์ชันดึงปุ่มกลับเข้าคลาสหลักอย่างถูกต้อง เพื่อให้ปุ่ม UI เรียกใช้ได้ง่ายๆ
    public void SelectIncineratorTool()
    {
        SelectItemToPlace(4);
        Debug.Log("🗑️ [Placement System] ผู้เล่นเลือกเครื่องกำจัดกล่องดำ (Incinerator) ผ่านระบบสแต็กหลัก!");
    }

    public void ToggleDeleteMode()
    {
        isDeleteMode = true;
        if (currentPlacingObject != null) Destroy(currentPlacingObject);
    }

    // 💥 [ฟังก์ชันใหม่]: ปุ่มนิวเคลียร์ กดทีเดียวลบสายพานและกล่องพัสดุเกลี้ยงฉาก!
    public void ResetEntireScene()
    {
        isDeleteMode = false;
        if (currentPlacingObject != null) Destroy(currentPlacingObject);

        // 1. ค้นหาและทำลายสายพานทุกชิ้นในฉาก
        NodeConnector[] allBelts = FindObjectsByType<NodeConnector>(FindObjectsSortMode.None);
        foreach (var belt in allBelts)
        {
            Destroy(belt.transform.root.gameObject);
        }

        // 2. ค้นหาและทำลายกล่องพัสดุแดง/น้ำเงิน/ดำ ทั้งหมดที่วิ่งค้างอยู่
        GameObject[] clones = GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (GameObject target in clones)
        {
            if (target.name.Contains("(Clone)") && !target.name.Contains("Conveyor") && !target.name.Contains("Spawner") && !target.name.Contains("Incinerator"))
            {
                Destroy(target);
            }
        }

        // ล้างค่าตัวเลขบนบอร์ดนับสถิติให้กลับเป็น 0 พร้อมกันทีเดียว
        if (ScoreManager.Instance != null) ScoreManager.Instance.ResetStats();
        Debug.Log("🧹 [ระบบรีเซ็ต] ทำความสะอาดโรงงานพร้อมเริ่มสร้างใหม่เรียบร้อย!");
    }
}