using UnityEngine;
using TMPro;

public class EnemyFOV : MonoBehaviour
{
    public Transform player;
    public float fovAngle = 90f;
    public float viewDistance = 15f;
    public LayerMask wallMask;
    public TMP_Text directionText;

    bool PlayerInFOV()
    {
        Vector3 toPlayer = (player.position - transform.position).normalized;
        float dot = Vector3.Dot(transform.forward, toPlayer);
        float angle = Mathf.Acos(dot) * Mathf.Rad2Deg;
        return angle <= fovAngle * 0.5f;
    }

    bool CanSeePlayer()
    {
        Vector3 dir = (player.position - transform.position).normalized;
        float dist = Vector3.Distance(transform.position, player.position);
        return !Physics.Raycast(transform.position, dir, dist, wallMask);
    }

    void UpdateDirection()
    {
        Vector3 toPlayer = (player.position - transform.position).normalized;
        float dotF = Vector3.Dot(transform.forward, toPlayer);
        float dotR = Vector3.Dot(transform.right, toPlayer);

        if (dotF > 0.5f)
            directionText.text = "Player: Front";
        else if (dotF < -0.5f)
            directionText.text = "Player: Behind";
        else if (dotR > 0f)
            directionText.text = "Player: Right";
        else
            directionText.text = "Player: Left";
    }

    void Update()
    {
        UpdateDirection();

        if (!PlayerInFOV())
            return;

        if (!CanSeePlayer())
            return;

        Vector3 lookDir = player.position - transform.position;
        lookDir.y = 0;
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 5f);

        float distance = Vector3.Distance(transform.position, player.position);
        Debug.Log("Player Seen | Distance: " + distance + " | Position: " + player.position);
    }
}
