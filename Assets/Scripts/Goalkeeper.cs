using UnityEngine;

public class Goalkeeper : MonoBehaviour
{
    [SerializeField] private Transform ball;
    [SerializeField] private float moveSpeed = 4.5f;
    [SerializeField] private float diveSpeed = 11f;
    [SerializeField] private float goalHalfWidth = 3f;
    [SerializeField] private float diveTriggerDistance = 8f;
    [SerializeField] private float minShotSpeed = 7f;
    [SerializeField] private float blockForce = 10f;
    [SerializeField] private float diveCooldown = 1.2f;
    [SerializeField] private float reactionDelay = 0.2f;

    private Vector3 startPos;
    private Vector3 moveAxis;
    private Vector3 forwardAxis;
    private Rigidbody ballRb;
    private Animator animator;
    private float nextDiveTime;
    private float nextReactionTime;
    private Vector3 targetPos;

    void Start()
    {
        startPos = transform.position;
        moveAxis = transform.right;
        forwardAxis = transform.forward;
        animator = GetComponent<Animator>();
        if (ball != null)
        {
            ballRb = ball.GetComponent<Rigidbody>();
        }
    }

    void Update()
    {
        if (ball == null) return;

        if (Time.time >= nextReactionTime)
        {
            float offset = Mathf.Clamp(Vector3.Dot(ball.position - startPos, moveAxis), -goalHalfWidth, goalHalfWidth);
            targetPos = startPos + moveAxis * offset;
            nextReactionTime = Time.time + reactionDelay;
        }

        float lateralDelta = Vector3.Dot(targetPos - transform.position, moveAxis);
        float currentSpeed = moveSpeed;

        if (ballRb != null)
        {
            float dist = Vector3.Distance(transform.position, ball.position);
            Vector3 toKeeper = (transform.position - ball.position).normalized;
            float approachSpeed = Vector3.Dot(ballRb.linearVelocity, toKeeper);

            if (dist < diveTriggerDistance && approachSpeed > minShotSpeed)
            {
                currentSpeed = diveSpeed;
                if (animator != null && Time.time >= nextDiveTime)
                {
                    int diveDir = lateralDelta < 0f ? -1 : 1;
                    animator.SetInteger("DiveDir", diveDir);
                    animator.SetTrigger("Dive");
                    nextDiveTime = Time.time + diveCooldown;
                }
            }
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPos, currentSpeed * Time.deltaTime);

        if (animator != null)
        {
            float moveInput = Mathf.Abs(lateralDelta) > 0.15f ? Mathf.Sign(lateralDelta) : 0f;
            animator.SetFloat("MoveX", moveInput, 0.1f, Time.deltaTime);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball") && ballRb != null)
        {
            Vector3 deflectDir = (forwardAxis + Vector3.up * 0.25f).normalized;
            ballRb.linearVelocity = Vector3.zero;
            ballRb.AddForce(deflectDir * blockForce, ForceMode.Impulse);
        }
    }
}