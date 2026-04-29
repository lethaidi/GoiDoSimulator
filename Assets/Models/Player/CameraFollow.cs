using UnityEngine;
using System.Collections;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;

    [Header("Camera Settings")]
    public Vector3 offset = new Vector3(0, 5f, -8f);
    public float followSpeed = 5f;
    public float rotateSpeed = 5f;

    [Header("Rotation Clamp Settings")]
    private float maxPitch = 30f;
    private float maxRoll = 20f;
    public float mP, mR;

    private Quaternion initialRotationOffset;

    // Shake variables
    private bool isShaking = false;
    public float shakeDuration = 0f;
    public float shakeMagnitude = 0.2f;
    private Vector3 shakeOffset;

    void Start()
    {
        if (target != null)
        {
            offset = transform.position - target.position;
            initialRotationOffset = Quaternion.Inverse(target.rotation) * transform.rotation;
        }
    }

    void LateUpdate()
    {
        ChangeAngleCam();
        FollowTarget();

        if (isShaking)
            ApplyShake();
    }

    void FollowTarget()
    {
        if (target == null) return;

        Quaternion desiredRotation = target.rotation * initialRotationOffset;

        Vector3 euler = desiredRotation.eulerAngles;
        euler.x = ClampAngle(euler.x, -maxPitch, maxPitch);
        euler.z = ClampAngle(euler.z, -maxRoll, maxRoll);

        Quaternion limitedRotation = Quaternion.Euler(euler);
        transform.rotation = Quaternion.Slerp(transform.rotation, limitedRotation, rotateSpeed * Time.deltaTime);

        Vector3 desiredPosition = target.position + transform.rotation * Quaternion.Inverse(initialRotationOffset) * offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime) + shakeOffset;
    }

    private float ClampAngle(float angle, float min, float max)
    {
        if (angle > 180f) angle -= 360f;
        return Mathf.Clamp(angle, min, max);
    }

    void ChangeAngleCam()
    {
        PlayerMove pm = target.GetComponent<PlayerMove>();
        if (pm.isExploded)
        {
            maxPitch = mP;
            maxRoll = mR;

            // Gọi shake 1 LẦN
            if (!isShaking)
                StartShake(shakeDuration, shakeMagnitude);
        }
    }

    // ============ SHAKE CAMERA =============

    void StartShake(float duration, float magnitude)
    {
        shakeDuration = duration;
        shakeMagnitude = magnitude;
        StartCoroutine(ShakeRoutine());
    }

    IEnumerator ShakeRoutine()
    {
        isShaking = true;

        while (shakeDuration > 0f)
        {
            shakeOffset = Random.insideUnitSphere * shakeMagnitude;
            shakeDuration -= Time.deltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
    }

    void ApplyShake()
    {
        // xử lý trong LateUpdate, không cần gì thêm
    }
}
