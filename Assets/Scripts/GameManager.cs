using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public int world { get; private set; }
    public int level { get; private set; }
    public int lives { get; private set; }
    public int coins { get; private set; } = 0;

    private void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
    private void Start()
    {
        Application.targetFrameRate = 120;
        Newgame();
    }
    private void Newgame()
    {
        lives = 3;
        coins = 0;

        Loadlevel(1, 1);
    }
    public void GameOver()
    {
        Newgame();
    }
    public void Loadlevel(int world, int level)
    {
        this.world = world;
        this.level = level;

        SceneManager.LoadScene($"{world}-{level}");
    }
    public void resetLevel(float delay)
    {
        CancelInvoke(nameof(resetLevel));
        Invoke(nameof(resetLevel), delay);
    }
    public void resetLevel()
    {
        lives--;

        if (lives > 0)
        {
            Loadlevel(world, level);
        }
        else
        {
            GameOver();
        }
    }
    public void AddCoin()
    {
        coins++;

        if (coins == 100)
        {
            coins = 0;
        }
    }
    public void AddLife()
    {
        lives++;
    }
}
