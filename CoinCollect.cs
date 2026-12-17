using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    public float rotationSpeed = 90f;
    private bool collected = false;

    void Update()
    {
        transform.Rotate(Vector3.up,
            rotationSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!collected &&
            other.GetComponent<PlayerMovement>() != null &&
            GameManager.Instance != null &&
            !GameManager.Instance.gameOver)
        {
            collected = true;
            GameManager.Instance.CollectCoin();
            Destroy(gameObject);
        }
    }
}