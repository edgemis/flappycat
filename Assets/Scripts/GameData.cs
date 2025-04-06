using System.Xml;
using UnityEngine;
using Unity.Properties;

namespace Zoomies
{
public class GameData
{
    [CreateProperty]
    public int Score { get; set; }    
    [CreateProperty]
    public int HighScore { get; set; }    
    [CreateProperty]
    public float Time { get; set; }
    [CreateProperty]
    public GameState State { get; set; }
}

public enum GameState
{
    Menu, 
    InGame,
    Paused,
    GameOver,
}
}
