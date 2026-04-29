using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    public Transform target, target1;
    private NavMeshAgent agent;
    public GameObject customer;
    public bool isReach = false, isCall = false;
    public Transform boat;
    public float rotateDuration = 1f;
    public PlayerMove playerMove;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (target != null)
            agent.SetDestination(target.position);
    }

    void Update()
    {
        if (playerMove == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                playerMove = playerObj.GetComponent<PlayerMove>();
            }
        }
        if (target1 == null)
        {
            GameObject outsidePoint = GameObject.FindWithTag("Outside");
            target1 = outsidePoint.transform;
        }
        // Nếu chưa có target → đi tìm
        if (target == null)
        {
            StartCoroutine(WaitFind());
            return;
        }

        // Nếu có target → cập nhật đường đi
        agent.SetDestination(target.position);

        // Kiểm tra khoảng cách đến target
        float distance = Vector3.Distance(transform.position, target.position);
        if (distance <= 5f)
        {
            isReach = true;
            // Dừng di chuyển khi đã đến gần
            agent.isStopped = true;
        }
        else
        {
            isReach = false;
            agent.isStopped = false;
        }

        if(isReach)
        {
            CallCustomer();
        }
    }

    IEnumerator WaitFind()
    {
        // Đợi 3 giây rồi tìm lại
        yield return new WaitForSeconds(3f);

        customer = GameObject.FindWithTag("Customer");
        if (customer != null)
        {
            target = customer.transform;
        }
    }

    void CallCustomer()
    {
        if (customer != null && !isCall)
        {
            CustomerCall customerCall = customer.GetComponent<CustomerCall>();
            if (customerCall != null)
            {
                customerCall.GetBoat(transform);
            }
            isCall = true;
        }
    }

    void WaitGoOutside()
    {
        target = target1;
    }

    void Hit()
    {
        StartCoroutine(FlipBoat());
    }

    IEnumerator FlipBoat()
    {
        agent.speed = 0;
        Quaternion startRot = boat.rotation;
        Quaternion endRot = startRot * Quaternion.Euler(-22.858f, 7.771f, 83.647f);

        float t = 0;

        while (t < 0.5f)
        {
            t += Time.deltaTime / rotateDuration;
            boat.rotation = Quaternion.Lerp(startRot, endRot, t);
            yield return null;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Customer"))
        {
            target = target1;
        }
        if (other.CompareTag("Player"))
        {
            Hit();
            if (playerMove != null)
            {
                playerMove.Explode();
            }
        }
    }
    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Outside"))
        {
            Destroy(gameObject);
        }
    }
}
