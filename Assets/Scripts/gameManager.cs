using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject startText;
    [SerializeField] private Transform player;
    [SerializeField] private TMP_Text scoreText;

    [SerializeField] private AudioSource backgroundMusic;
    
    private Rigidbody2D playerRB;
    
    public bool isGameOver = false;
    public bool gameStarted = false;
    
    private float startX;
    private int score = 0;

    void Start()
    {
        playerRB = player.GetComponent<Rigidbody2D>();
        
        gameOverPanel.SetActive(false);
        startText.SetActive(true);
        
        playerRB.simulated = false;
        
        startX = player.position.x;
        scoreText.text = "Score: 0";
    }

    void Update()
    {
        if (isGameOver)
        {
            return;
        }

        if (!gameStarted)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                StartGame();
            }
        }
        
        int distance = Mathf.FloorToInt(player.position.x - startX);

        score = Mathf.Max(score, distance);
        
        scoreText.text = "Score: " + score;
    }

    public void StartGame()
    {
        gameStarted = true;
        
        startText.SetActive(false);
        
        playerRB.simulated = true;
        
        backgroundMusic.Play();
    }
    
    public void GameOver()
    {
        isGameOver = true;
        gameOverPanel.SetActive(true);
        
        backgroundMusic.Stop();
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}