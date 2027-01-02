using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;
using StarterAssets;

public class UDPHandReceiver : MonoBehaviour
{
    [SerializeField] private int port = 5052;
    [SerializeField] private Transform ball;
    [SerializeField] private float kickForce = 18f;
    [SerializeField] private float kickUpward = 0.25f;
    [SerializeField] private float kickRange = 2.5f;
    [SerializeField] private float shootCooldown = 0.6f;
    [SerializeField] private float cameraTurnSpeed = 1.5f;

    private UdpClient client;
    private Thread receiveThread;
    private volatile bool running;
    private Player player;

    private float moveX;
    private float moveY;
    private int sprintFlag;
    private int jumpFlag;
    private int shootFlag;
    private float nextShootTime;

    private StarterAssetsInputs inputs;
    private Rigidbody ballRb;

    void Start()
    {
        player = GetComponent<Player>();
        inputs = GetComponent<StarterAssetsInputs>();
        if (ball != null)
        {
            ballRb = ball.GetComponent<Rigidbody>();
        }
        running = true;
        receiveThread = new Thread(ReceiveLoop);
        receiveThread.IsBackground = true;
        receiveThread.Start();
    }

    private void ReceiveLoop()
    {
        client = new UdpClient(port);
        IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, 0);

        while (running)
        {
            try
            {
                byte[] data = client.Receive(ref anyIP);
                string text = Encoding.UTF8.GetString(data);
                string[] parts = text.Split(',');
                if (parts.Length == 5)
                {
                    float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out moveX);
                    float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out moveY);
                    int.TryParse(parts[2], out sprintFlag);
                    int.TryParse(parts[3], out jumpFlag);
                    int.TryParse(parts[4], out shootFlag);
                }
            }
            catch { }
        }
    }

    void Update()
    {
        if (inputs != null)
        {
            float forwardAssist = (moveX != 0f && moveY == 0f) ? 0.8f : moveY;
            inputs.MoveInput(new Vector2(moveX, forwardAssist));
            inputs.LookInput(new Vector2(moveX * cameraTurnSpeed, 0f));
            inputs.SprintInput(sprintFlag == 1);
            inputs.JumpInput(jumpFlag == 1);
        }

        if (inputs != null)
        {
            float forwardAssist = (moveX != 0f && moveY == 0f) ? 0.5f : moveY;
            inputs.MoveInput(new Vector2(moveX, forwardAssist));
            inputs.LookInput(new Vector2(moveX * cameraTurnSpeed, 0f));
            inputs.SprintInput(sprintFlag == 1);
            inputs.JumpInput(jumpFlag == 1);

            if (shootFlag == 1 && Time.time >= nextShootTime)
            {
                nextShootTime = Time.time + shootCooldown;
                inputs.ShootInput(true);
            }
            else if (shootFlag == 0)
            {
                inputs.ShootInput(false);
            }
        }
    }

    private void KickBall()
    {
        if (ball == null || ballRb == null) return;
        if (Vector3.Distance(transform.position, ball.position) > kickRange) return;

        ball.SetParent(null);
        ballRb.isKinematic = false;
        Vector3 dir = (transform.forward + Vector3.up * kickUpward).normalized;
        ballRb.linearVelocity = Vector3.zero;
        ballRb.AddForce(dir * kickForce, ForceMode.Impulse);
    }

    void OnApplicationQuit()
    {
        running = false;
        if (client != null) client.Close();
        if (receiveThread != null && receiveThread.IsAlive) receiveThread.Abort();
    }
}