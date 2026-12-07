using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{

    public GameObject playerPrefab;
    public GameObject enemyOnePrefab;
    public GameObject enemyTwoPrefab;
    public GameObject bossEnemyPrefab;
    public GameObject cloudPrefab;
    public GameObject rightBarrierPrefab;
    public GameObject leftBarrierPrefab;
    public GameObject powerupPrefab;
    public GameObject coinPrefab;
    public GameObject audioPlayer;
    public GameObject gameOverUI; // GameObject that will control the game over screen
    public GameObject gameWinUI;

    public AudioClip powerupSound;
    public AudioClip powerdownSound;

    public bool coinShower;
    public bool scoreDoubler;

    public TextMeshProUGUI livesText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI powerupText;

    public float horizontalScreenSize;
    public float verticalScreenSize;

    public int score;
    public int cloudMove;

    private bool gameOver;
    private bool gameWin;
    private bool thereIsBoss;

    // Start is called before the first frame update
    void Start()
    {
      
        horizontalScreenSize = 10f;
        verticalScreenSize = 6.5f;
        score = 0;
        cloudMove = 1;
        gameOver = false;
        gameWin = false;
        thereIsBoss = false;
        AddScore(0);
        Instantiate(playerPrefab, transform.position, Quaternion.identity);
        CreateSky();
        CreateBarriers();
        InvokeRepeating("CreateEnemy", 1, 3);
        InvokeRepeating("CreateEnemyTwo", 2, 4);
        InvokeRepeating("CreateCoin", 1, 3);
        StartCoroutine(SpawnPowerup());
        powerupText.text = "No powerups yet!";
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver && Input.GetKeyDown(KeyCode.R)) // *DO NOT DELETE THIS CODE IN CASE SOMETHING BREAKS WITH THE GAME OVER SCREEN*
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        CreateBoss(); // The game will be constantly checking to see if the player has reached 30 or more points
    }

    private void CreateBarriers()
    {
        Instantiate(rightBarrierPrefab);
        Instantiate(leftBarrierPrefab);
    }

    void CreateEnemy()
    {
        Instantiate(enemyOnePrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, verticalScreenSize, 0), Quaternion.Euler(180, 0, 0));
    }
    void CreateEnemyTwo()
    {
        Instantiate(enemyTwoPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, verticalScreenSize, 0), Quaternion.Euler(180, 0, 0));
    }

    void CreatePowerup()
    {
        Instantiate(powerupPrefab, new Vector3(Random.Range(-horizontalScreenSize * 0.8f, horizontalScreenSize * 0.8f), Random.Range(-verticalScreenSize * 0.8f, verticalScreenSize * 0.8f), 0), Quaternion.identity);
    }
    void CreateCoin()
    {
        Instantiate(coinPrefab, new Vector3(Random.Range(-horizontalScreenSize + 3, horizontalScreenSize - 3), Random.Range(-verticalScreenSize + 5, verticalScreenSize), 0), Quaternion.identity);
    }

    void CreateSky()
    {
        for (int i = 0; i < 30; i++)
        {
            Instantiate(cloudPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize), Random.Range(-verticalScreenSize, verticalScreenSize), 0), Quaternion.identity);
        }

    }

    IEnumerator SpawnPowerup()
    {
        float spawnTime = Random.Range(3, 5);
        yield return new WaitForSeconds(spawnTime);
        CreatePowerup();
        StartCoroutine(SpawnPowerup());
    }
    public void ManagePowerupText(int powerupType)
    {
        switch (powerupType)
        {
            case 1:
                powerupText.text = "Speed!";
                break;
            case 2:
                powerupText.text = "Shield!";
                break;
            case 3:
                powerupText.text = "Double Score!";
                break;
            case 4:
                powerupText.text = "Coin Shower!";
                break;
            default:
                powerupText.text = "No powerups yet!";
                break;

        }
    }

    public void PlaySound(int whichSound)
    {
        switch (whichSound)
        {
            case 1:
                audioPlayer.GetComponent<AudioSource>().PlayOneShot(powerupSound);
                break;
            case 2:
                audioPlayer.GetComponent<AudioSource>().PlayOneShot(powerdownSound);
                break;
        }
    }

    public void AddScore(int earnedScore)
    {
        if (scoreDoubler == true)
        {
            earnedScore = earnedScore * 2;

        }
        score = score + earnedScore;


        scoreText.text = "Score: " + score;
    }    
    // Spawns boss plane once the player has over 30 points
    void CreateBoss()
    {
        if (score >= 30 && !thereIsBoss)
        {
            thereIsBoss = true;
            Instantiate(bossEnemyPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, 5f, 0), Quaternion.Euler(180, 0, 0));
        }
    }

    public void ChangeLivesText(int currentLives)
    {
        livesText.text = "Lives: " + currentLives;
    }
    // Shows Game Over screen
    public void GameOver()
    {
        gameOverUI.SetActive(true);
        gameOver = true;
        CancelInvoke();
        cloudMove = 0;
    }
    // Shows "You won!"
    public void GameWin()
    {
        gameWinUI.SetActive(true);
        gameWin = true;
        CancelInvoke();
        cloudMove = 0;
    }
    // Allows the player to restart the game
    public void OnRestartButton()
    {
        SceneManager.LoadScene("Game");
    }
    // Takes the player back to the main menu
    public void OnMainMenuButton()
    {
        SceneManager.LoadScene("TitleScreen");
    }
    // Quits the game
    public void OnQuitButton()
    {
        Application.Quit();
    }
}