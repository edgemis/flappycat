using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using System;
using System.Globalization;

namespace Zoomies
{
    public class BackendAPI : MonoBehaviour
    {
        private const string highscoreURL = "https://tuularantala.com/flappycat.php";
        private List<ScoreEntry> scores = new();

        public static BackendAPI Instance { get; private set; } 
        public List<ScoreEntry> Scores { get { return scores; } }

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
            DontDestroyOnLoad(this.gameObject);  
        }

        private void Start()
        {
            GetLeaderboard();
        }

        public void GetLeaderboard()
        {
            StartCoroutine(GetsLeaderBoard(scores));
        }

        public void PostScore(string name, int score, float time)
        {
            StartCoroutine(PostsScore(name, score, time));
        }

        IEnumerator GetsLeaderBoard(List<ScoreEntry> scores)
        {
            WWWForm form = new WWWForm();
            form.AddField("get_leaderboard", "true");

            using (UnityWebRequest request = UnityWebRequest.Post(highscoreURL, form))
            {
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success) {
                    Debug.Log(request.error);
                }
                else
                {
                    scores.Clear();
                    Debug.Log("Leaderboard retrieved");
                    string contents = request.downloadHandler.text;
                    using (StringReader reader = new StringReader(contents))
                    {
                        string line;
                        
                        while ((line = reader.ReadLine()) != null)
                        {
                            ScoreEntry entry = new ScoreEntry();
                            entry.Name = line;
                            try
                            {
                                entry.Score = Int32.Parse(reader.ReadLine());
                            }
                            catch (Exception e)
                            {
                                Debug.Log("Invalid score: " + e);
                                continue;
                            }

                            scores.Add(entry);
                            
                        }
                    }
                }
            }
        }

        IEnumerator PostsScore(string name, int score, float time)
        {
            WWWForm form = new WWWForm();
            form.AddField("post_score", "true");
            form.AddField("name", name);
            form.AddField("score", score);
            form.AddField("time", time.ToString("F3", CultureInfo.InvariantCulture));
            using (UnityWebRequest request = UnityWebRequest.Post(highscoreURL, form))
            {
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success) 
                {
                    Debug.Log(request.error);
                }
                else
                {
                    Debug.Log("Score posted!");
                }
            }
        }
    }

    public struct ScoreEntry
    {
        public string Name;
        public int Score;
    }
}