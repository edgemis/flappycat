using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Collections;

public class UIHandler : MonoBehaviour
{
    [SerializeField] private UIDocument hudDoc;
    [SerializeField] private UIDocument pauseDoc;
    [SerializeField] private UIDocument gameOverDoc;
    [SerializeField] private AudioSource audioSource; 

    private List<KeyCode> confirmKeys = new List<KeyCode>(new KeyCode[]{KeyCode.Return, KeyCode.Space});
    private GameData data;
    private GameState prevState;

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

        playAction = InputSystem.actions.FindAction("Play");
        backAction = InputSystem.actions.FindAction("Back");
        pauseAction = InputSystem.actions.FindAction("Pause");
        quitAction = InputSystem.actions.FindAction("Quit");
    }

    public void InitGame()
    {
        hudDoc.gameObject.SetActive(true);
        Button pauseButton = hudDoc.rootVisualElement.Q<Button>("Pause");
        pauseButton.RegisterCallback<ClickEvent>(e => {HandlePauseClick();});
        pauseButton.RegisterCallback<KeyDownEvent>(e => {  if (e.keyCode == KeyCode.Return)  HandlePauseClick();});

        hudDoc.rootVisualElement.dataSource = data;
        Label scoreLabel = hudDoc.rootVisualElement.Q<Label>("Score");
        scoreLabel.SetBinding(nameof(Label.text), new DataBinding
        {
            dataSourcePath = new PropertyPath(nameof(GameData.Score)),
            bindingMode = BindingMode.ToTarget
        });
        Label timeLabel = hudDoc.rootVisualElement.Q<Label>("Time");
        var timeBinding = new DataBinding{
            dataSourcePath = new PropertyPath(nameof(GameData.Time)),
            bindingMode = BindingMode.ToTarget
        };
        timeBinding.sourceToUiConverters.AddConverter((ref float t) => ((int)t).ToString() + " s");
        timeLabel.SetBinding(nameof(Label.text), timeBinding);

        Label howToLabel = hudDoc.rootVisualElement.Q<Label>("HowTo");
        StartCoroutine(Hide(howToLabel, 3));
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
        Button playButton = gameOverDoc.rootVisualElement.Q<Button>("Play");
        playButton.RegisterCallback<ClickEvent>(e => {HandlePlayClick();});
        playButton.RegisterCallback<KeyDownEvent>(e => {  if (confirmKeys.Contains(e.keyCode)) HandlePlayClick();});
        playButton.Focus(); 

        Button returnButton = gameOverDoc.rootVisualElement.Q<Button>("Return");
        returnButton.RegisterCallback<ClickEvent>(e => {HandleReturnClick();});
        returnButton.RegisterCallback<KeyDownEvent>(e => { if (confirmKeys.Contains(e.keyCode)) HandleReturnClick();});

        gameOverDoc.rootVisualElement.dataSource = data;
        Label scoreLabel = gameOverDoc.rootVisualElement.Q<Label>("HighScore");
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
        Label scoreLabel = pauseDoc.rootVisualElement.Q<Label>("HighScore");
        scoreLabel.SetBinding(nameof(Label.text), new DataBinding
        {
            dataSourcePath = new PropertyPath(nameof(GameData.HighScore)),
            bindingMode = BindingMode.ToTarget
        });

        Button quitButton = pauseDoc.rootVisualElement.Q<Button>("Quit");
        quitButton.RegisterCallback<ClickEvent>(e => {HandleQuitClick();});
        quitButton.RegisterCallback<KeyDownEvent>(e => { if (confirmKeys.Contains(e.keyCode)) HandleReturnClick();});

    }

    private void ShowPauseUI()
    {
        pauseDoc.rootVisualElement.visible = true;
        var button = hudDoc.rootVisualElement.Q<Button>("Pause");
        button.text = "Un<u>pause</u>";
    }

    private void HidePauseUI()
    {
        pauseDoc.rootVisualElement.visible = false;
        var button = hudDoc.rootVisualElement.Q<Button>("Pause");
        button.text = "<u>Pause</u>";
    }
    
    private void ShowGameOverUI()
    {
        HidePauseUI();
        gameOverDoc.rootVisualElement.visible = true;
        hudDoc.rootVisualElement.Q<Button>("Pause").visible = false;
        StartCoroutine(DisableButtons(new List<Button>{gameOverDoc.rootVisualElement.Q<Button>("Play"), gameOverDoc.rootVisualElement.Q<Button>("Return")}, 0.5f));
    }

    private IEnumerator DisableButtons(List<Button> buttons, float duration)
    {
        foreach (var button in buttons) button.SetEnabled(false);
        yield return new WaitForSeconds(duration);
        foreach (var button in buttons) button.SetEnabled(true);
    }
  
    public void HandlePlayClick()
    {
        if (!gameOverDoc.rootVisualElement.Q<Button>("Play").visible) return;
        audioSource.Play();
        SceneManager.LoadScene("Game");
    }

    private void HandlePauseClick()
    {
        if (!hudDoc.rootVisualElement.Q<Button>("Pause").visible) return;
        audioSource.Play();
        GameManager.Instance.PauseGame();
    }

    public void HandleReturnClick()
    {
        if (!gameOverDoc.rootVisualElement.Q<Button>("Return").visible) return;
        audioSource.Play();
        SceneManager.LoadScene("MainMenu");
    }

    public void HandleQuitClick()
    {
        if (!pauseDoc.rootVisualElement.Q<Button>("Quit").visible) return;
        audioSource.Play();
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
