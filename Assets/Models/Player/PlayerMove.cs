using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("Movement Settings")]
    public float forwardSpeed = 5f;
    public float rotateSpeed = 50f;
    public bool turnLeft, turnRight;

    private Rigidbody rb;
    public bool isExploded = false, istesst = false;

    public GameObject customer;
    public bool isCall = false;

    [Header("Explosion Settings")]
    public float sinkSpeed = 0.5f;
    public Transform boat;

    [Header("Animation")]
    public Animator animator;

    public GameObject callBut;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.useGravity = true;
        }
    }

    void Update()
    {
        if (customer == null)
        {
            customer = GameObject.FindWithTag("Customer");
        }

        if (isExploded)
        {
            return;
        }

        HandleInput();
        AnimationManagement();

        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            // tăng tốc độ thuyền
            forwardSpeed += 5f;
        }
        DistanceToCustomer();
    }

    void HandleInput()
    {
        if (turnLeft && turnRight)
        {
            transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);
        }
        else if (turnRight)
        {
            transform.Rotate(Vector3.up * -rotateSpeed * Time.deltaTime);
        }
        else if (turnLeft)
        {
            transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.A)) turnLeft = true;
        if (Input.GetKeyUp(KeyCode.A)) turnLeft = false;
        if (Input.GetKeyDown(KeyCode.D)) turnRight = true;
        if (Input.GetKeyUp(KeyCode.D)) turnRight = false;

        if (Input.GetKeyDown(KeyCode.W))
        {
            Explode();
        }
    }

    // ------------------------------------------------------------
    // ❗ EXPLODE → COROUTINE
    // ------------------------------------------------------------
    public void Explode()
    {
        if (isExploded) return;
        isExploded = true;

        StartCoroutine(ExplodeRotate());
    }

    IEnumerator ExplodeRotate()
    {
        istesst = true;

        BoatFloatLocal boatScrt = boat.GetComponent<BoatFloatLocal>();
        if (boatScrt != null)
        {
            boatScrt.enabled = false;
        }
        yield return new WaitForSeconds(0.3f);
        Quaternion startRot = boat.rotation;
        Quaternion endRot = startRot * Quaternion.Euler(-12.426f, -8.845f, 143.635f);

        float t = 0f;
        float duration = 0.5f;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            boat.rotation = Quaternion.Lerp(startRot, endRot, t);
            yield return null;
        }
    }

    void AnimationManagement()
    {
        if (turnLeft && !turnRight)
        {
            animator.SetBool("isRight", true);
            animator.SetBool("isLeft", false);
            animator.SetBool("isStraight", false);
        }
        else if (turnRight && !turnLeft)
        {
            animator.SetBool("isRight", false);
            animator.SetBool("isLeft", true);
            animator.SetBool("isStraight", false);
        }
        else if (turnLeft && turnRight)
        {
            animator.SetBool("isRight", false);
            animator.SetBool("isLeft", false);
            animator.SetBool("isStraight", true);
        }
        else
        {
            animator.SetBool("isRight", false);
            animator.SetBool("isLeft", false);
            animator.SetBool("isStraight", false);
        }
    }

    public void CallCustomer()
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

    void DistanceToCustomer()
    {
        if (customer == null) return;
        float distance = Vector3.Distance(transform.position, customer.transform.position);

        if (distance <= 5f)
        {
            CallBut button = callBut.GetComponent<CallBut>();
            button.image.SetActive(true);
        }
        else
        {
            CallBut button = callBut.GetComponent<CallBut>();
            button.image.SetActive(false);
        }
    }

    public void HoldLeftButton()
    {
        turnLeft = true;
    }
    public void ReleaseLeftButton()
    {
        turnLeft = false;
    }
    public void HoldRightButton()
    {
        turnRight = true;
    }
    public void ReleaseRightButton()
    {
        turnRight = false;
    }
}
