using UnityEngine;
using UnityEngine.SceneManagement;

public class BirdController : MonoBehaviour
{
    public float flapForce = 6f;

    private Rigidbody2D rb;
    private bool isGameOver = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            rb.linearVelocity = Vector2.up * flapForce;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isGameOver) return;

        if (collision.gameObject.CompareTag("Ground") ||
            collision.gameObject.CompareTag("Pipe") ||
            collision.transform.root.CompareTag("Pipe"))
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        isGameOver = true;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.simulated = false;

        PipeSpawner spawner = FindFirstObjectByType<PipeSpawner>();
        if (spawner != null)
        {
            spawner.enabled = false;
        }

        PipeMover[] allPipes = FindObjectsByType<PipeMover>(FindObjectsSortMode.None);
        for (int i = 0; i < allPipes.Length; i++)
        {
            allPipes[i].enabled = false;
        }

        Time.timeScale = 0f;
        Debug.Log("Game Over - nhấn Space hoặc R để chơi lại");
    }

    private void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}