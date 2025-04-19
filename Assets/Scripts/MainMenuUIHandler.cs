using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System;

namespace Zoomies
{
    public class MainMenuUIHandler : MonoBehaviour
    {
        private const string BUTTON_PLAY = "MainPlay";
        private const string BUTTON_LEADERBOARD = "LeaderboardsButton";
        private const string LABEL_HIGHSCORE = "HighScore";
        private const string TEXT_HIGHSCORE = "High Score: {0}";
        private const string FIELD_NAME = "NameEntry";
        private const string DEFAULT_NAME = "KittyMeow";

        [SerializeField] private UIDocument uiDoc;
        [SerializeField] private UIDocument leaderboardsDoc;

        private InputAction playAction;
        private InputAction rankingsAction;
        private TextField nameEntry;
        private bool textfieldFocused;

        private void Start()
        {
            playAction = InputSystem.actions.FindAction(Constants.Actions.PLAY);  
            rankingsAction = InputSystem.actions.FindAction(Constants.Actions.RANK);
        }

        public void InitMainMenu(float highScore)
        {
            Button playButton = uiDoc.rootVisualElement.Q<Button>(BUTTON_PLAY);
            playButton.RegisterCallback<ClickEvent>(e => {HandlePlayClick();});
            playButton.RegisterCallback<NavigationSubmitEvent>(e => {HandlePlayClick();});

            playButton.Focus();   

            Button leaderboardButton = uiDoc.rootVisualElement.Q<Button>(BUTTON_LEADERBOARD);
            leaderboardButton.RegisterCallback<ClickEvent>(e => {HandleLeaderboardClick();});
            leaderboardButton.RegisterCallback<NavigationSubmitEvent>(e => {HandleLeaderboardClick();});

            Label scoreLabel = uiDoc.rootVisualElement.Q<Label>(LABEL_HIGHSCORE);
            scoreLabel.text = String.Format(TEXT_HIGHSCORE, highScore);

            var playerName = PlayerPrefs.GetString(Constants.Prefs.PLAYERNAME);
            if (string.IsNullOrEmpty(playerName))
            {
                playerName = DEFAULT_NAME + UnityEngine.Random.Range(0,9999);
                PlayerPrefs.SetString(Constants.Prefs.PLAYERNAME, playerName);
            }
            nameEntry = uiDoc.rootVisualElement.Q<TextField>(FIELD_NAME);
            nameEntry.textEdition.placeholder = playerName;
            nameEntry.RegisterCallback<FocusInEvent>(e => textfieldFocused = true);
            nameEntry.RegisterCallback<FocusOutEvent>(e => textfieldFocused = false);
        }
            
        public void HandlePlayClick()
        {
            if (!String.IsNullOrEmpty(nameEntry.value)) PlayerPrefs.SetString(Constants.Prefs.PLAYERNAME, nameEntry.value);
            AudioPlayer.Instance.Play();
            SceneManager.LoadScene(Constants.Scenes.GAME);
        }

        public void HandleLeaderboardClick()
        {
            leaderboardsDoc.gameObject.SetActive(true);   
        }

        private void Update()
        {
            if (!textfieldFocused) 
            {
                if (playAction.triggered) HandlePlayClick();
                if (rankingsAction.triggered) HandleLeaderboardClick();
            } 
        }
    }
}
