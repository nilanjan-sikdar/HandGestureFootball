using UnityEngine;

public class Goal : MonoBehaviour
{
    private int counter = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        counter = counter + 1;
        if (other.gameObject.tag.Equals("Ball"))
        {
            Debug.Log("Goal! " + counter);
        }
        Ball ball = other.GetComponent<Ball>();
        if (ball != null)
        {
            ball.ResetBall();
        }
    }
}