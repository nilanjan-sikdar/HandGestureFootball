using System.Data;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private Transform transformPlayer;
    private bool stickToPlayer;
    private Transform playerBallPosition;
    private float ballSpeed;
    private Vector3 previousLocation;
    Player scriptPlayer;
    private Vector3 startPos;
    private Rigidbody rb;

    public bool StickToPlayer { get => stickToPlayer; set => stickToPlayer = value; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
        rb = GetComponent<Rigidbody>();
        playerBallPosition = transformPlayer.Find("ballLocation");
        scriptPlayer = transformPlayer.GetComponent<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!stickToPlayer)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, transformPlayer.position);
            if (distanceToPlayer < 1f)
            {
                stickToPlayer = true;
                scriptPlayer.BallAttachedToPlayer = this;
            }
        }
        else
        {
            Vector2 currentLocation = new Vector2(transform.position.x, transform.position.z);
            ballSpeed = Vector2.Distance(currentLocation, previousLocation) / Time.deltaTime;
            transform.position = playerBallPosition.position;
            transform.Rotate(new Vector3(transformPlayer.right.x, 0, transformPlayer.right.z), ballSpeed, Space.World);
            previousLocation = currentLocation;
        }
    }
    public void ResetBall()
    {
        stickToPlayer = false;
        if (scriptPlayer != null)
        {
            scriptPlayer.BallAttachedToPlayer = null;
        }
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        transform.position = startPos;
    }
}
