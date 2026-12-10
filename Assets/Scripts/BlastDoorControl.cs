using UnityEngine;

public class BlastDoorController : MonoBehaviour
{
    public Vector3 openPosition = new Vector3(-12.5f, 1.5f, -2.5f);
    public Vector3 closedPosition = new Vector3(-9.0f, 1.5f, -2.5f);
    public float speed = 8f;
    private bool isClosed = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isClosed = !isClosed;
        }

        Vector3 target = isClosed ? closedPosition : openPosition;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }
}