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
        private const string LABEL_HIGHSCORE = "HighScore";
        private const string TEXT_HIGHSCORE = "High Score: {0}";

        [SerializeField] private UIDocument uiDoc;

        private InputAction playAction;

        private void Start()
        {
            playAction = InputSystem.actions.FindAction(Constants.Actions.PLAY);  
        }

        public void InitMainMenu(float highScore)
        {
            Button playButton = uiDoc.rootVisualElement.Q<Button>(BUTTON_PLAY);
            playButton.RegisterCallback<ClickEvent>(e => {HandlePlayClick();});
            playButton.RegisterCallback<NavigationSubmitEvent>(e => {HandlePlayClick();});

            playButton.Focus();   

            Label scoreLabel = uiDoc.rootVisualElement.Q<Label>(LABEL_HIGHSCORE);
            scoreLabel.text = String.Format(TEXT_HIGHSCORE, highScore);
        }
            
        public void HandlePlayClick()
        {
            AudioPlayer.Instance.Play();
            SceneManager.LoadScene(Constants.Scenes.GAME);
        }

        private void Update()
        {
            if (playAction.triggered) HandlePlayClick();
        }
    }
}
