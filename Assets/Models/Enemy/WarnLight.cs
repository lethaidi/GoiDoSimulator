using System.Collections;
using UnityEngine;

public class WarnLight : MonoBehaviour
{
    public Transform player;
    public LineRenderer line;
    public float showTime = 4f;
    public float blinkSpeed = 5f;
    public LayerMask wallMask; // Layer tường
    [HideInInspector] public Vector3 lastTargetPos;

    void Start()
    {
        line.enabled = false;
        line.useWorldSpace = true;
        line.positionCount = 2;

        if (player == null)
            player = GameObject.FindWithTag("Player")?.transform;

        StartCoroutine(LineWarning());
    }

    public IEnumerator LineWarning()
    {
        yield return null;
        line.enabled = true;

        float timer = 0f;
        float maxDistance = 500f; // tăng maxDistance để chắc chắn chạm tường

        while (timer < showTime)
        {
            if (player == null) yield break;

            float lineOffsetY = -0.7f; // Độ sâu so với mặt nước
            Vector3 startPos = transform.position + Vector3.up + Vector3.up * lineOffsetY;
            Vector3 targetPos = new Vector3(player.position.x, startPos.y, player.position.z);
            Vector3 dir = (targetPos - startPos).normalized;

            Vector3 endPoint = startPos + dir * maxDistance;

            if (Physics.Raycast(startPos, dir, out RaycastHit hit, maxDistance, wallMask))
            {
                endPoint = hit.point;
                Debug.Log($"[WarnLight] Hit wall: {hit.collider.name}");
            }


            // Vẽ debug ray trong Scene
            Debug.DrawRay(startPos, dir * maxDistance, Color.yellow);

            // Cập nhật LineRenderer
            line.SetPosition(0, startPos);
            line.SetPosition(1, endPoint);
            lastTargetPos = endPoint;

            // Nhấp nháy
            float a = Mathf.PingPong(Time.time * blinkSpeed, 1f);
            Color warnColor = new Color(1f, 0f, 0f, a);
            line.startColor = warnColor;
            line.endColor = warnColor;


            timer += Time.deltaTime;
            yield return null;
        }

        line.enabled = false;
    }
}
