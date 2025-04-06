using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Collections;

namespace Zoomies
{
    public class UIHandler : MonoBehaviour
    {
        private const string BUTTON_PLAY = "Play";
        private const string BUTTON_PAUSE = "Pause";
        private const string BUTTON_RETURN = "Return";
        private const string BUTTON_QUIT = "Quit";
        private const string LABEL_HIGHSCORE = "HighScore";
        private const string LABEL_SCORE = "Score";
        private const string LABEL_TIME = "Time";
        private const string LABEL_HOWTO = "HowTo";
        private const string TEXT_PAUSE = "<u>Pause</u>";
        private const string TEXT_UNPAUSE = "Un<u>pause</u>";
        private const float HOWTO_DURATION = 3;
        private const float DISABLE_DURATION = 0.5f;

        [SerializeField] private UIDocument hudDoc;
        [SerializeField] private UIDocument pauseDoc;
        [SerializeField] private UIDocument gameOverDoc;

        private GameData data;
        private GameState prevState;    
        
        private Button playButton;
        private Button pauseButton;
        private Button returnButton;
        private Button quitButton;

        private InputAction playAction;
        private InputAction backAction;
        private InputAction pauseAction;
        private InputAction quitAction;

        public void InitUIs(GameData data)
        {
            this.data = data;
            InitGame();
            InitGameOver();
            InitPause();

            playAction = InputSystem.actions.FindAction(Constants.Actions.PLAY);
            backAction = InputSystem.actions.FindAction(Constants.Actions.BACK);
            pauseAction = InputSystem.actions.FindAction(Constants.Actions.PAUSE);
            quitAction = InputSystem.actions.FindAction(Constants.Actions.QUIT);
        }

        public void InitGame()
        {
            hudDoc.gameObject.SetActive(true);
            pauseButton = hudDoc.rootVisualElement.Q<Button>(BUTTON_PAUSE);
            // use PointerDownEvent instead of ClickEvent to prevent conflict with Jump action
            pauseButton.RegisterCallback<PointerDownEvent>(e => {HandlePauseClick();},TrickleDown.TrickleDown);      
            pauseButton.RegisterCallback<NavigationSubmitEvent>(e => {HandlePauseClick();});

            hudDoc.rootVisualElement.dataSource = data;
            Label scoreLabel = hudDoc.rootVisualElement.Q<Label>(LABEL_SCORE);
            scoreLabel.SetBinding(nameof(Label.text), new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(GameData.Score)),
                bindingMode = BindingMode.ToTarget
            });
            Label timeLabel = hudDoc.rootVisualElement.Q<Label>(LABEL_TIME);
            var timeBinding = new DataBinding{
                dataSourcePath = new PropertyPath(nameof(GameData.Time)),
                bindingMode = BindingMode.ToTarget
            };
            timeBinding.sourceToUiConverters.AddConverter((ref float t) => ((int)t).ToString() + " s");
            timeLabel.SetBinding(nameof(Label.text), timeBinding);

            Label howToLabel = hudDoc.rootVisualElement.Q<Label>(LABEL_HOWTO);
            StartCoroutine(Hide(howToLabel, HOWTO_DURATION));
        }

        private IEnumerator Hide(Label label, float duration)
        {
            yield return new WaitForSeconds(duration);
            label.visible = false;
        }

        private void InitGameOver()
        {
            gameOverDoc.gameObject.SetActive(true);
            gameOverDoc.rootVisualElement.visible = false;
            playButton = gameOverDoc.rootVisualElement.Q<Button>(BUTTON_PLAY);
            playButton.RegisterCallback<ClickEvent>(e => {HandlePlayClick();});
            playButton.RegisterCallback<NavigationSubmitEvent>(e => {HandlePlayClick();});

            returnButton = gameOverDoc.rootVisualElement.Q<Button>(BUTTON_RETURN);
            returnButton.RegisterCallback<ClickEvent>(e => {HandleReturnClick();});
            returnButton.RegisterCallback<NavigationSubmitEvent>(e => {HandleReturnClick();});

            gameOverDoc.rootVisualElement.dataSource = data;
            Label scoreLabel = gameOverDoc.rootVisualElement.Q<Label>(LABEL_HIGHSCORE);
            scoreLabel.SetBinding(nameof(Label.text), new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(GameData.HighScore)),
                bindingMode = BindingMode.ToTarget
            });
        }

        private void InitPause()
        {
            pauseDoc.gameObject.SetActive(true);
            pauseDoc.rootVisualElement.visible = false;
            pauseDoc.rootVisualElement.dataSource = data;
            Label scoreLabel = pauseDoc.rootVisualElement.Q<Label>(LABEL_HIGHSCORE);
            scoreLabel.SetBinding(nameof(Label.text), new DataBinding
            {
                dataSourcePath = new PropertyPath(nameof(GameData.HighScore)),
                bindingMode = BindingMode.ToTarget
            });

            quitButton = pauseDoc.rootVisualElement.Q<Button>(BUTTON_QUIT);
            quitButton.RegisterCallback<ClickEvent>(e => {HandleQuitClick();});
            quitButton.RegisterCallback<NavigationSubmitEvent>(e => {HandleQuitClick();});
        }

        private void ShowPauseUI()
        {
            pauseDoc.rootVisualElement.visible = true;
            pauseButton.text = TEXT_UNPAUSE;
        }

        private void HidePauseUI()
        {
            pauseDoc.rootVisualElement.visible = false;
            pauseButton.text = TEXT_PAUSE;
            // force focus away from pause button
            playButton.Focus(); 
        }
        
        private void ShowGameOverUI()
        {
            HidePauseUI();
            gameOverDoc.rootVisualElement.visible = true;
            pauseButton.visible = false;
            StartCoroutine(DisableButtons(DISABLE_DURATION));
        }

        private IEnumerator DisableButtons(float duration)
        {
            // disable buttons so player can't instantly mash into new game
            var buttons = new List<Button>{playButton, returnButton};
            foreach (var button in buttons) button.SetEnabled(false);
            yield return new WaitForSeconds(duration);
            foreach (var button in buttons) button.SetEnabled(true);
            playButton.Focus(); 
        }
    
        public void HandlePlayClick()
        {
            if (!playButton.visible) return;
            AudioPlayer.Instance.Play();
            SceneManager.LoadScene(Constants.Scenes.GAME);
        }

        private void HandlePauseClick()
        {
            if (!pauseButton.visible) return;
            AudioPlayer.Instance.Play();
            GameManager.Instance.PauseGame();
        }

        public void HandleReturnClick()
        {
            if (!returnButton.visible) return;
            AudioPlayer.Instance.Play();
            SceneManager.LoadScene(Constants.Scenes.MENU);
        }

        public void HandleQuitClick()
        {
            if (!quitButton.visible) return;
            AudioPlayer.Instance.Play();
            GameManager.Instance.GameOver();
        }

        private void Update()
        {
            if (playAction.triggered) HandlePlayClick();
            if (backAction.triggered) HandleReturnClick();
            if (pauseAction.triggered) HandlePauseClick();
            if (quitAction.triggered) HandleQuitClick();

            if (data.State != prevState)
            {
                if (data.State == GameState.Paused) ShowPauseUI();
                else if (data.State == GameState.GameOver) ShowGameOverUI();
                else if (data.State == GameState.InGame) HidePauseUI();
            }
            prevState = data.State;
        }
    }
}
