using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Pillar pillarPrefab;
    [SerializeField] private Transform spawnArea;
    [SerializeField] private Transform spawnAreaTop;
    [SerializeField] private Transform destroyArea;
    [SerializeField] private Transform gameOverArea;
    [SerializeField] private float spawnGapDefault;
    [SerializeField] private float spawnGapVariance;
    [SerializeField] private float speed;
    //[SerializeField] private float maxSpeed;
    [SerializeField] private float speedIncrement;
    [SerializeField] private HUDHandler hudHandler;
    [SerializeField] private Player player;    
    [SerializeField] private UIDocument gameOverUI;

    private Vector2 direction = new Vector2(-1,0);

    private List<Pillar> pillars = new();
    private float totalTimer = 0;
    private float distance = 0;
    private float spawnGap;
    private int score;
    private bool over;

    private GameData gameData = new();
    
    public static GameManager Instance { get; private set; }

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
    
    private void HandleplayClick()
    {
        SceneManager.LoadScene("Game");
    }

    void Start()
    {
        spawnGap = 0;
        hudHandler.Init(gameData);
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
        if (distance >= spawnGap)
        {
            distance = 0;
            speed += speedIncrement;
            var gapRng = Random.Range(-spawnGapVariance, spawnGapVariance);
            spawnGap = spawnGapDefault + gapRng;
//            Debug.Log(spawnGap);
            var rng = Random.Range(0,2);
            var spawnPoint = rng > 0 ? spawnAreaTop : spawnArea;
            //var spawnPoint = spawnArea;
            var pillar =Instantiate(pillarPrefab, spawnPoint);
            pillars.Add(pillar);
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
    }

    private void GameOver()
    {
        over = true;
        player.Meow();
        gameOverUI.gameObject.SetActive(true);
        Button playButton = gameOverUI.rootVisualElement.Q<Button>("Play");
        playButton.RegisterCallback<ClickEvent>(e => {HandleplayClick();});
        playButton.RegisterCallback<KeyDownEvent>(e => {HandleplayClick();});

    }

    public void AddScore(int points)
    {
        score += points;
        Debug.Log(score);
        gameData.Score = score;
    }
}
