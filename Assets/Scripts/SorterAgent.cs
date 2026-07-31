using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class SorterAgent : Agent
{
    public float swingAngle = 45f;
    public float swingSpeed = 15f;
    private Quaternion targetRotation;

    void Start()
    {
        targetRotation = transform.localRotation;
    }

    public override void OnEpisodeBegin()
    {
        targetRotation = Quaternion.Euler(0, 0, 0);
        transform.localRotation = targetRotation;
    }

    // 🌟 นี่คือ "สัมผัสที่ 6" ที่เพิ่มเข้ามา: ส่งค่าองศาปัจจุบันให้ AI รู้ตัว!
    public override void CollectObservations(VectorSensor sensor)
    {
        // ดึงองศาแกน Y (ซ้าย/ขวา)
        float currentAngle = transform.localEulerAngles.y;

        // Unity ให้ค่า 0-360 เราต้องแปลงให้อยู่ในรูป -180 ถึง 180 ให้ AI เข้าใจง่ายๆ
        if (currentAngle > 180f) currentAngle -= 360f;

        // ส่งค่าเข้าสมอง (หารด้วย swingAngle เพื่อให้เป็นเลขสวยๆ ประมาณ -1 ถึง 1)
        sensor.AddObservation(currentAngle / swingAngle);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        AddReward(-0.001f); // บทลงโทษ

        int moveAction = actions.DiscreteActions[0];

        if (moveAction == 0)
        {
            targetRotation = Quaternion.Euler(0, 0, 0);
        }
        else if (moveAction == 1)
        {
            targetRotation = Quaternion.Euler(0, -swingAngle, 0);
        }
        else if (moveAction == 2)
        {
            targetRotation = Quaternion.Euler(0, swingAngle, 0);
        }
    }

    void FixedUpdate()
    {
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, Time.fixedDeltaTime * swingSpeed);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var discreteActionsOut = actionsOut.DiscreteActions;
        discreteActionsOut[0] = 0;

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            discreteActionsOut[0] = 1;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            discreteActionsOut[0] = 2;
        }
    }
}