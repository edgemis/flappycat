using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


public class GameManager : MonoBehaviour
{
    [SerializeField] private Pillar pillarPrefab;
    [SerializeField] private List<BgObject> bgObjectPrefabs;
    [SerializeField] private Transform spawnArea;
    [SerializeField] private Transform spawnAreaTop;
    [SerializeField] private Transform destroyArea;
    [SerializeField] private Transform gameOverArea;
    [SerializeField] private float spawnGapDefault;
    [SerializeField] private float spawnGapVariance;
    [SerializeField] private float speed;
    [SerializeField] private float speedIncrement;
    [SerializeField] private UIHandler hudHandler;
    [SerializeField] private UIHandler gameOverHudHandler;
    [SerializeField] private UIHandler pauseHudHandler;
    [SerializeField] private Player player;    

    private Vector2 direction = new Vector2(-1,0);

    private List<Pillar> pillars = new();
    private List<BgObject> bgObjects = new();
    private float totalTimer = 0;
    private float distance = 0;
    private float propDistance = 0;
    private float spawnGap;
    private float propGap;
    private bool over;
    private bool paused;

    private GameData gameData = new();
    
    public static GameManager Instance { get; private set; }
    public bool Over{get{return over;}}
    public bool Paused{get{return paused;}}

    private void Awake() 
    { 
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
    }

    void Start()
    {
        Time.timeScale = 1;
        spawnGap = 0;
        propGap = spawnGapDefault * 2;
        hudHandler.InitGame(gameData);
        var highScore = PlayerPrefs.GetInt("high_score");
        gameData.HighScore = highScore;
        player.SetActive(true);
    }

    void Update()
    {
        if (over) return;
        if (player.transform.position.x < gameOverArea.position.x)
        {
            GameOver();
            return;
        }

        var dt = Time.deltaTime;
        totalTimer += dt;
        gameData.Time = totalTimer;
        distance += dt * speed;
        propDistance += dt * speed;
        if (distance >= spawnGap)
        {
            distance = 0;
            speed += speedIncrement;
            var gapRng = Random.Range(-spawnGapVariance, spawnGapVariance);
            spawnGap = spawnGapDefault + gapRng;
            var rng = Random.Range(0,2);
            var spawnPoint = rng > 0 ? spawnAreaTop : spawnArea;
            var pillar =Instantiate(pillarPrefab, spawnPoint);
            pillars.Add(pillar);
        }

        if (propDistance >= propGap)
        {
            var rng = Random.Range(0,bgObjectPrefabs.Count);
            var obj = Instantiate(bgObjectPrefabs[rng], spawnArea);
            bgObjects.Add(obj);
            propDistance = 0;
        }

        List<Pillar> pillarsToRemove = new();
        foreach (var pillar in pillars)
        {
            pillar.Move(direction * speed);
            if (pillar.transform.position.x < destroyArea.position.x) pillarsToRemove.Add(pillar);
        }

        foreach (var pillar in pillarsToRemove)
        {
            pillars.Remove(pillar);
            Destroy(pillar.gameObject);
        }

        List<BgObject> objectsToRemove = new();
        foreach (var obj in bgObjects)
        {
            obj.Move(direction * speed);
            if (obj.transform.position.x < destroyArea.position.x) objectsToRemove.Add(obj);
        }

        foreach (var obj in objectsToRemove)
        {
            bgObjects.Remove(obj);
            Destroy(obj.gameObject);
        }
    }

    private void GameOver()
    {
        over = true;
        player.Meow();
        player.SetActive(false);
        gameOverHudHandler.gameObject.SetActive(true);
        gameOverHudHandler.InitGameOver(gameData);
        if (gameData.Score > gameData.HighScore) 
        {
            gameData.HighScore = gameData.Score;
            PlayerPrefs.SetInt("high_score", gameData.HighScore);
        }
    }

    public void AddScore(int points)
    {
        if (over) return;
        gameData.Score += points;
        gameData.Score = gameData.Score;
    }

    public void PauseGame()
    {
        if (!paused)
        {
            Time.timeScale = 0;
            paused = true;
            pauseHudHandler.gameObject.SetActive(true);
            pauseHudHandler.InitPause(gameData);
        }
        else 
        {
            Time.timeScale = 1;
            paused = false;
            pauseHudHandler.gameObject.SetActive(false);
        }
    }
}
