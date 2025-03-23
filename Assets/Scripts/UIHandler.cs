using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class UIHandler : MonoBehaviour
{
    [SerializeField] private UIDocument uiDoc;

    private List<KeyCode> confirmKeys = new List<KeyCode>(new KeyCode[]{KeyCode.Return, KeyCode.Space});

    public void InitMainMenu()
    {
        Button playButton = uiDoc.rootVisualElement.Q<Button>("Play");
        playButton.RegisterCallback<ClickEvent>(e => {HandlePlayClick();});
        playButton.RegisterCallback<KeyDownEvent>(e => {if (confirmKeys.Contains(e.keyCode)) HandlePlayClick();});  
        playButton.Focus();   
    }

    public void InitGame(GameData data)
    {
        Button pauseButton = uiDoc.rootVisualElement.Q<Button>("Pause");
        pauseButton.RegisterCallback<ClickEvent>(e => {HandlePauseClick();});
        pauseButton.RegisterCallback<KeyDownEvent>(e => {  if (e.keyCode == KeyCode.Return)  HandlePauseClick();});
        //pauseButton.Focus();

        uiDoc.rootVisualElement.dataSource = data;
        Label scoreLabel = uiDoc.rootVisualElement.Q<Label>("Score");
        scoreLabel.SetBinding(nameof(Label.text), new DataBinding
        {
            dataSourcePath = new PropertyPath(nameof(GameData.Score)),
            bindingMode = BindingMode.ToTarget
        });
        Label timeLabel = uiDoc.rootVisualElement.Q<Label>("Time");
        var timeBinding = new DataBinding{
            dataSourcePath = new PropertyPath(nameof(GameData.Time)),
            bindingMode = BindingMode.ToTarget
        };
        timeBinding.sourceToUiConverters.AddConverter((ref float t) => ((int)t).ToString() + "s");
        timeLabel.SetBinding(nameof(Label.text), timeBinding);
        


    }

    public void InitGameOver(GameData data)
    {
        Button playButton = uiDoc.rootVisualElement.Q<Button>("Play");
        playButton.RegisterCallback<ClickEvent>(e => {HandlePlayClick();});
        playButton.RegisterCallback<KeyDownEvent>(e => {  if (confirmKeys.Contains(e.keyCode)) HandlePlayClick();});
        playButton.Focus(); 

        Button returnButton = uiDoc.rootVisualElement.Q<Button>("Return");
        returnButton.RegisterCallback<ClickEvent>(e => {HandleReturnClick();});
        returnButton.RegisterCallback<KeyDownEvent>(e => { if (confirmKeys.Contains(e.keyCode)) HandleReturnClick();});

        uiDoc.rootVisualElement.dataSource = data;
        Label scoreLabel = uiDoc.rootVisualElement.Q<Label>("HighScore");
        scoreLabel.SetBinding(nameof(Label.text), new DataBinding
        {
            dataSourcePath = new PropertyPath(nameof(GameData.HighScore)),
            bindingMode = BindingMode.ToTarget
        });
    }

    public void InitPause(GameData data)
    {
        uiDoc.rootVisualElement.dataSource = data;
        Label scoreLabel = uiDoc.rootVisualElement.Q<Label>("HighScore");
        scoreLabel.SetBinding(nameof(Label.text), new DataBinding
        {
            dataSourcePath = new PropertyPath(nameof(GameData.HighScore)),
            bindingMode = BindingMode.ToTarget
        });
    }

        
    public void HandlePlayClick()
    {
        if (!gameObject.activeInHierarchy) return;
        SceneManager.LoadScene("Game");
    }

    public void HandlePauseClick()
    {
        if (!gameObject.activeInHierarchy) return;
        GameManager.Instance.PauseGame();
        var button = uiDoc.rootVisualElement.Q<Button>("Pause");
        //if (button == null) return;
        if (GameManager.Instance.Paused) button.text = "Un<u>pause</u>";
        else button.text = "<u>Pause</u>";
    }

    public void HandleReturnClick()
    {
        if (!gameObject.activeInHierarchy) return;
        SceneManager.LoadScene("MainMenu");
    }

}
