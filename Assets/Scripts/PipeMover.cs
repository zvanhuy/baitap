using UnityEngine;

public class PipeMover : MonoBehaviour
{
    public float moveSpeed = 3f;

    void Update()
    {
        if (Time.timeScale == 0f) return;

        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}