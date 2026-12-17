using UnityEngine;

public class MovingHazard : MonoBehaviour
{
    public float moveDistance = 8f;
    public float moveSpeed = 2f;
    public float timePenalty = 10f;

    private Vector3 startPosition;
    private float lastHitTime = -2f;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (GameManager.Instance.gameOver)
            return;

        float movement = Mathf.Sin(Time.time * moveSpeed)
            * moveDistance;

        transform.position = startPosition +
            new Vector3(movement, 0, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() != null)
        {
            GameManager gm = GameManager.Instance;

            if (!gm.gameOver && Time.time - lastHitTime >= 2f)
            {
                gm.timeRemaining = Mathf.Max(
                    0f, gm.timeRemaining - timePenalty);

                lastHitTime = Time.time;
            }
        }
    }
}