using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CustomerCall : MonoBehaviour
{
    public string address, goal;
    public Sprite avatar;
    public MessageManager messageManager;
    public Transform sitBoat;
    public bool isReach = false, isCall = false, isGoal = false, isJumpOut = false;
    private Rigidbody rb;
    public NPCAnimation nPCAnimation;
    public bool isReachWater = false;
    public List<string> goals = new List<string>();

    // ===== NEW =====
    public Transform targetBoat = null;
    public bool isJumping = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        RandomGoal();
        if (goal == address) RandomGoal();
    }

    void Update()
    {
        if (goal == address) RandomGoal();

        if (messageManager == null)
            messageManager = FindObjectOfType<MessageManager>();

        if (messageManager != null)
            messageManager.SetUpMessage(address, goal, avatar);

        if (isJumpOut)
            StartCoroutine(WaitDisAppear());

        if (isReachWater)
            ReachWater();
    }

    IEnumerator WaitDisAppear()
    {
        yield return new WaitForSeconds(0f);
        Destroy(gameObject);
    }

    void ReachWater()
    {
        transform.SetParent(null);
        isReachWater = true;
    }

    // ======================================
    //      LUÔN TÌM PLAYER GẦN NHẤT
    // ======================================
    public void GetBoat(Transform player)
    {
        if (isJumping) return;

        targetBoat = player;
        if (targetBoat == null) return;

        float distance = Vector3.Distance(transform.position, targetBoat.position);

        if (distance < 15f)
            isReach = true;

        if (isReach)
        {
            JumpIntoBoat(targetBoat);
            isJumping = true;
        }
    }

    // ======================================
    //      NHẢY VÀO THUYỀN (LẤY SITBOAT TỪ PLAYER)
    // ======================================
    void JumpIntoBoat(Transform boat)
    {
        StartCoroutine(WaitSetParent(boat));
    }

    IEnumerator WaitSetParent(Transform boat)
    {
        yield return new WaitForSeconds(0.5f);
        transform.SetParent(boat);

        // Tìm SitBoat con của Player
        Transform sit = boat.Find("SitBoat");
        if (sit == null)
        {
            Debug.LogError("Không tìm thấy SitBoat trong Player: " + boat.name);
            yield break;
        }

        sitBoat = sit;
        StartCoroutine(BezierJumpCoroutine(sitBoat, boat));
    }

    IEnumerator BezierJumpCoroutine(Transform target, Transform boat)
    {
        nPCAnimation.PlayStartJump();

        Vector3 startPos = transform.position;
        Vector3 control1 = startPos + Vector3.up * 0.5f;
        Vector3 control2 = target.position + Vector3.up * 1f;
        Vector3 endPos = target.position;

        float duration = 3f;
        float elapsed = 0f;

        if (rb != null)
        {
            rb.useGravity = false;
            rb.velocity = Vector3.zero;
        }

        while (elapsed < duration)
        {
            float t = elapsed / duration;

            Vector3 bezierPos =
                Mathf.Pow(1 - t, 3) * startPos +
                3 * Mathf.Pow(1 - t, 2) * t * control1 +
                3 * (1 - t) * Mathf.Pow(t, 2) * control2 +
                Mathf.Pow(t, 3) * endPos;

            if (rb != null)
                rb.MovePosition(bezierPos);
            else
                transform.position = bezierPos;

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (rb != null)
        {
            rb.MovePosition(endPos);
            rb.useGravity = true;
        }
        else
        {
            transform.position = endPos;
        }
    }

    void RandomGoal()
    {
        if (goals.Count == 0) return;
        int index = Random.Range(0, goals.Count);
        goal = goals[index];
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(goal))
            isGoal = true;

        if (other.CompareTag("Player"))
            nPCAnimation.PlayEndJump();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            isReachWater = true;

        if (other.CompareTag(goal))
            isGoal = false;
    }
}
