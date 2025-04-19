using UnityEngine;

namespace Zoomies
{
    public static class Constants
    {
        public static class Scenes
        {
            public const string GAME = "Game";
            public const string MENU = "MainMenu";
        }
        
        public static class Tags
        {
            public const string POT = "Pot";
            public const string PLAYER = "Player";
            public const string FLOOR = "Floor";
        }

        public static class Layers
        {
            public const string PLAYER = "Player";
        }

        public static class Actions
        {
            public const string JUMP = "Jump";
            public const string PLAY = "Play";
            public const string BACK = "Back";
            public const string PAUSE = "Pause";
            public const string QUIT = "Quit";
            public const string RANK = "Rank";
        }

        public static class Prefs
        {
            public const string HIGHSCORE = "high_score";
            public const string PLAYERNAME = "player_name";
        }
    }
}
