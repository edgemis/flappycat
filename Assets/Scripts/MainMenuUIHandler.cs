using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System;

public class MainMenuUIHandler : MonoBehaviour
{
    [SerializeField] private UIDocument uiDoc;
    [SerializeField] private AudioSource audioSource; 

    private List<KeyCode> confirmKeys = new List<KeyCode>(new KeyCode[]{KeyCode.Return, KeyCode.Space});
    private InputAction playAction;

    private void Start()
    {
        playAction = InputSystem.actions.FindAction("Play");  
    }

    public void InitMainMenu(float highScore)
    {
        Button playButton = uiDoc.rootVisualElement.Q<Button>("Play");
        playButton.RegisterCallback<ClickEvent>(e => {HandlePlayClick();});
        playButton.RegisterCallback<KeyDownEvent>(e => {if (confirmKeys.Contains(e.keyCode)) HandlePlayClick();});  
        playButton.Focus();   

        Label scoreLabel = uiDoc.rootVisualElement.Q<Label>("HighScore");
        scoreLabel.text = "High Score: "+ highScore;
    }
        
    public void HandlePlayClick()
    {
        audioSource.Play();
        SceneManager.LoadScene("Game");
    }

    private void Update()
    {
        if (playAction.triggered) HandlePlayClick();
    }
}
