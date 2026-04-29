using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyAttack : MonoBehaviour
{
    [Header("Move Settings")]
    public float baseSpeed = 3f;
    [HideInInspector] public float moveSpeed = 0f;
    public float acceleration = 2f;

    [Header("Attack")]
    public bool isAttack = false;
    public bool isHit = false;
    public Transform player;
    private Vector3 attackDirection;

    [Header("Wave Settings (applied to model child)")]
    public float waveHeight = 0.5f;
    public float waveSpeed = 1.0f;
    public float tiltAmount = 5f;
    public Transform boatModel; // assign: Mesh/Model child (local movement only)
    private Vector3 modelStartLocalPos;
    private Quaternion modelStartLocalRot;

    [Header("Explosion Settings")]
    public bool isExploded = false;
    public float sinkSpeed = 0.6f;

    private Rigidbody rb;
    private WarnLight warnLight;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // đảm bảo Rigidbody cho phép MovePosition
        rb.isKinematic = false;
        rb.useGravity = false;            // tuỳ game, nếu bạn dùng Buoyancy thì có thể false
        rb.constraints = RigidbodyConstraints.FreezeRotation; // chỉ khoá rotation nếu muốn

        if (boatModel == null)
        {
            // cố gắng tìm child có tên "Model" hoặc gán chính transform nếu không tìm thấy
            if (transform.childCount > 0)
                boatModel = transform.GetChild(0);
            else
                boatModel = transform;
        }

        modelStartLocalPos = boatModel.localPosition;
        modelStartLocalRot = boatModel.localRotation;

        StartCoroutine(InitAfterSpawn());
    }

    IEnumerator InitAfterSpawn()
    {
        yield return null;

        if (player == null)
            player = GameObject.FindWithTag("Player")?.transform;

        warnLight = GetComponent<WarnLight>();
        moveSpeed = 0f;

        yield return new WaitForSeconds(0.1f);

        StartCoroutine(WaitAttack());
    }

    void Update()
    {
        // Nếu đã nổ, xử lý sink/destroy và exit
        if (isExploded)
        {
            // SinkAfterExplosion() vẫn dùng transform vì object đang kinematic/chìm
            SinkAfterExplosion();
            return;
        }

        // Apply wave motion **chỉ cho model con** để không ảnh hưởng physics position
        ApplyWaveMotion();

        if (isHit) return;

        // Rotation/look logic vẫn ở Update ok (không di chuyển rb ở đây)
        if (!isAttack && player != null)
        {
            Vector3 lookDir = player.position - transform.position;
            lookDir.y = 0f;
            if (lookDir != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(lookDir);
        }
    }

    void FixedUpdate()
    {
        // Movement vật lý phải ở FixedUpdate
        if (isExploded) return;

        if (isAttack)
        {
            moveSpeed = Mathf.MoveTowards(moveSpeed, baseSpeed, acceleration * Time.fixedDeltaTime);

            Vector3 move = transform.forward * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + move);
        }
    }

    // ================= Wave (only model local transform) =================
    void ApplyWaveMotion()
    {
        if (boatModel == null) return;

        float wave = Mathf.Sin(Time.time * waveSpeed) * waveHeight;
        float tilt = Mathf.Sin(Time.time * waveSpeed) * tiltAmount;

        // Chỉ thay đổi local position + local rotation của model con
        Vector3 localPos = modelStartLocalPos + new Vector3(0f, wave, 0f);
        boatModel.localPosition = localPos;

        Quaternion localRot = Quaternion.Euler(tilt, 0f, -tilt) * modelStartLocalRot;
        boatModel.localRotation = localRot;
    }

    // ================= Attack flow =================
    IEnumerator WaitAttack()
    {
        if (warnLight != null)
            StartCoroutine(warnLight.LineWarning());

        float waitTime = (warnLight != null) ? warnLight.showTime : 0.5f;
        yield return new WaitForSeconds(waitTime);

        if (warnLight != null)
            attackDirection = (warnLight.lastTargetPos - transform.position).normalized;
        else if (player != null)
            attackDirection = (player.position - transform.position).normalized;
        else
            attackDirection = transform.forward;

        attackDirection.y = 0f;
        transform.rotation = Quaternion.LookRotation(attackDirection);

        moveSpeed = 0f;
        isAttack = true;
    }

    // ================= Explode / Hit =================
    public void Explode()
    {
        if (isExploded) return;

        isExploded = true;
        isAttack = false;
        isHit = true;

        // chuyển sang kinematic để chìm mượt nếu muốn
        rb.isKinematic = true;

        // Play explode rotation on model (coroutine)
        StartCoroutine(ExplodeRotateAndSink());
    }

    IEnumerator ExplodeRotateAndSink()
    {
        // rotate model
        Quaternion startRot = boatModel.localRotation;
        Quaternion endRot = startRot * Quaternion.Euler(-12.426f, -8.845f, 143.635f);

        float t = 0f;
        float duration = 0.5f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            boatModel.localRotation = Quaternion.Slerp(startRot, endRot, t);
            yield return null;
        }

        // sau đó chìm transform chính xuống
        float sinkTimer = 0f;
        while (transform.position.y > -10f)
        {
            transform.position += Vector3.down * sinkSpeed * Time.deltaTime;
            sinkTimer += Time.deltaTime;
            if (sinkTimer > 10f) break; // safety
            yield return null;
        }

        Destroy(gameObject);
    }

    void SinkAfterExplosion()
    {
        // backup sink (khi bạn muốn gọi sink mỗi Update)
        transform.position += Vector3.down * sinkSpeed * Time.deltaTime;
    }

    // ================= Collision =================
    void OnTriggerEnter(Collider other)
    {
        if (isExploded) return;

        if (other.CompareTag("Player"))
        {
            isHit = true;

            PlayerMove pm = other.GetComponent<PlayerMove>();
            if (pm != null)
                pm.Explode();

            Explode();
        }

        if (other.CompareTag("Wall"))
        {
            Explode();
        }
    }
}
