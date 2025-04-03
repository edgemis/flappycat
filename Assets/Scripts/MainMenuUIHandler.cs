using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System;

public class MainMenuUIHandler : MonoBehaviour
{
    private const string BUTTON_PLAY = "MainPlay";
    private const string LABEL_HIGHSCORE = "HighScore";
    private const string TEXT_HIGHSCORE = "High Score: {0}";

    [SerializeField] private UIDocument uiDoc;

    private List<KeyCode> confirmKeys = new List<KeyCode>(new KeyCode[]{KeyCode.Return, KeyCode.Space});
    private InputAction playAction;

    private void Start()
    {
        playAction = InputSystem.actions.FindAction(Constants.Actions.PLAY);  
    }

    public void InitMainMenu(float highScore)
    {
        Button playButton = uiDoc.rootVisualElement.Q<Button>(BUTTON_PLAY);
        playButton.RegisterCallback<ClickEvent>(e => {HandlePlayClick();});
        playButton.RegisterCallback<KeyDownEvent>(e => {if (confirmKeys.Contains(e.keyCode)) HandlePlayClick();});  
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
