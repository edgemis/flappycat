using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Zoomies
{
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
        [SerializeField] private float speedIncrement;
        [SerializeField] private UIHandler uiHandler;
        [SerializeField] private Player player;  
        [SerializeField] private List<BgObject> bgObjects;
        [SerializeField] private Light2D lightSource;
        [SerializeField] private Color colorChange;
        [SerializeField] private ObjectPool pool;

        private Vector2 direction = new Vector2(-1,0);
        private List<Pillar> pillars = new();
        private float totalTimer = 0;
        private float distance = 0;
        private float spawnGap;
        private GameData gameData = new();
        private bool dawning;
        
        public static GameManager Instance { get; private set; }
        public bool Over{get{ return gameData.State == GameState.GameOver; } }
        public bool Paused{get { return gameData.State == GameState.Paused; } }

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
            gameData.State = GameState.InGame;
            uiHandler.InitUIs(gameData);
            var highScore = PlayerPrefs.GetInt(Constants.Prefs.HIGHSCORE);
            gameData.HighScore = highScore;
            player.SetActive(true);
        }

        void Update()
        {
            foreach (var obj in bgObjects)
            {
                obj.Move(direction * speed);
                if (obj.transform.position.x < destroyArea.position.x) obj.transform.position = new Vector2(spawnArea.position.x, obj.transform.position.y);   
            }

            List<Pillar> pillarsToRemove = new();
            foreach (var pillar in pillars)
            {
                pillar.Move(direction * speed);
                if (pillar.GetPosition().x < destroyArea.position.x) pillarsToRemove.Add(pillar);
            }

            foreach (var pillar in pillarsToRemove)
            {
                pillars.Remove(pillar);
                pool.AddToPool(pillar);
            }

            if (Over) return;
            if (player.GetPosition().x < gameOverArea.position.x)
            {
                GameOver();
                return;
            }

            var dt = Time.deltaTime;
            var prevTime = (int)totalTimer;
            totalTimer += dt;
            gameData.Time = totalTimer;
            distance += dt * speed;
            if (distance >= spawnGap)
            {
                distance = 0;
                speed += speedIncrement;
                var gapRng = Random.Range(-spawnGapVariance, spawnGapVariance);
                spawnGap = spawnGapDefault + gapRng;
                var rng = Random.Range(0,2);
                var spawnPoint = rng > 0 ? spawnAreaTop : spawnArea;
                var pillar = pool.GetPillar(spawnArea);
                pillar.Init(spawnPoint.position);
                pillars.Add(pillar);
            }

            if ((int)totalTimer != prevTime){
                AdjustLighting();
            }
        }

        private void AdjustLighting()
        {
            if (lightSource.color.r <= 0) dawning = true;
            else if (lightSource.color.b >= 1) dawning = false;
            
            if (!dawning)
            {
                lightSource.color = new Color(lightSource.color.r - colorChange.r, lightSource.color.g - colorChange.g, lightSource.color.b - colorChange.b, lightSource.color.a);
            }
            else
            {
                lightSource.color = new Color(lightSource.color.r + colorChange.r, lightSource.color.g + colorChange.g, lightSource.color.b + colorChange.b, lightSource.color.a);
            }
        }

        public void GameOver()
        {
            gameData.State = GameState.GameOver;
            player.Meow();
            player.SetActive(false);
            if (gameData.Score > gameData.HighScore) 
            {
                gameData.HighScore = gameData.Score;
                PlayerPrefs.SetInt(Constants.Prefs.HIGHSCORE, gameData.HighScore);
            }
            Time.timeScale = 1;

            BackendAPI.Instance.PostScore( PlayerPrefs.GetString(Constants.Prefs.PLAYERNAME), gameData.Score, gameData.Time);
        }

        public void AddScore(int points)
        {
            if (Over) return;
            gameData.Score += points;
            gameData.Score = gameData.Score;
        }

        public void PauseGame()
        {
            if (!Paused && !Over)
            {
                Time.timeScale = 0;
                gameData.State = GameState.Paused;
            }
            else if (!Over)
            {
                Time.timeScale = 1;
                gameData.State = GameState.InGame;
            }
        }
    }
}
