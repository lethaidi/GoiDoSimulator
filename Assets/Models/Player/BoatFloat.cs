using UnityEngine;

public class BoatFloatLocal : MonoBehaviour
{
    [Header("Tham chiếu (thường là child object)")]
    public Transform boat;               // object sẽ lắc lư (nên là child của parent di chuyển)
    [Header("Sóng (relative to parent)")]
    public float waveHeight = 0.5f;      // biên độ sóng (local)
    public float waveSpeed = 1.0f;       // tốc độ sóng
    public float tiltAmount = 5f;        // góc nghiêng tối đa (độ)
    public float tiltSpeedMultiplier = 0.8f; // tần số cho trục z nếu muốn khác

    private Vector3 startLocalPos;
    private Quaternion startLocalRot;

    void Start()
    {
        if (boat == null)
            boat = this.transform; // nếu không set thì lấy chính object này

        // lưu vị trí/rotation local ban đầu để lắc lư tương đối
        startLocalPos = boat.localPosition;
        startLocalRot = boat.localRotation;
    }

    void Update()
    {
        // Tạo sóng dựa trên time
        float wave = Mathf.Sin(Time.time * waveSpeed) * waveHeight;

        // Di chuyển lên xuống theo local position (không ảnh hưởng world position)
        boat.localPosition = startLocalPos + new Vector3(0f, wave, 0f);

        // Nghiêng theo 2 trục (local) dựa trên sin/cos
        float tiltX = Mathf.Sin(Time.time * waveSpeed) * tiltAmount;
        float tiltZ = Mathf.Cos(Time.time * waveSpeed * tiltSpeedMultiplier) * tiltAmount;

        // Áp rotation local (kết hợp với rotation ban đầu)
        boat.localRotation = startLocalRot * Quaternion.Euler(tiltX, 0f, tiltZ);
    }

    // Nếu muốn reset về trạng thái ban đầu từ code khác
    public void ResetToStart()
    {
        if (boat == null) return;
        boat.localPosition = startLocalPos;
        boat.localRotation = startLocalRot;
    }
}
