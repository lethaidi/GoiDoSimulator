using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BuoyancyObject : MonoBehaviour
{
    [Header("Cài đặt lực cản")]
    public float underWaterDrag = 3f;
    public float underWaterAngularDrag = 1f;
    public float airDrag = 0f;
    public float airAngularDrag = 0.05f;

    [Header("Lực nổi")]
    public float floatingPower = 15f;

    [Header("Chiều cao mặt nước (tọa độ Y)")]
    public float waterHeight = 0f;

    [Header("Các điểm lực nổi (nên đặt quanh vật thể)")]
    public Transform[] floatPoints; // 4 điểm nổi

    private Rigidbody m_Rigidbody;
    private bool underwater;

    void Start()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        int pointsUnderwater = 0;

        // Lặp qua tất cả các điểm nổi
        foreach (Transform point in floatPoints)
        {
            float difference = point.position.y - waterHeight;

            // Nếu điểm nằm dưới mặt nước
            if (difference < 0f)
            {
                // Cường độ lực nổi tỉ lệ nghịch độ sâu
                float forceFactor = Mathf.Abs(difference);
                Vector3 uplift = -Physics.gravity * (forceFactor * floatingPower / floatPoints.Length);

                // Áp lực tại vị trí điểm nổi
                m_Rigidbody.AddForceAtPosition(uplift, point.position, ForceMode.Acceleration);
                pointsUnderwater++;
            }
        }

        // Kiểm tra trạng thái: có đang trong nước không
        if (pointsUnderwater > 0)
        {
            if (!underwater)
            {
                underwater = true;
                SwitchState(true);
            }
        }
        else
        {
            if (underwater)
            {
                underwater = false;
                SwitchState(false);
            }
        }
    }

    void SwitchState(bool isUnderwater)
    {
        if (isUnderwater)
        {
            m_Rigidbody.drag = underWaterDrag;
            m_Rigidbody.angularDrag = underWaterAngularDrag;
        }
        else
        {
            m_Rigidbody.drag = airDrag;
            m_Rigidbody.angularDrag = airAngularDrag;
        }
    }

#if UNITY_EDITOR
    // Hiển thị điểm lực nổi trong Scene view
    private void OnDrawGizmos()
    {
        if (floatPoints == null) return;

        Gizmos.color = Color.cyan;
        foreach (Transform p in floatPoints)
        {
            if (p != null)
                Gizmos.DrawSphere(p.position, 0.05f);
        }

        // Vẽ mặt nước
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(new Vector3(-10, waterHeight, 0), new Vector3(10, waterHeight, 0));
    }
#endif
}
