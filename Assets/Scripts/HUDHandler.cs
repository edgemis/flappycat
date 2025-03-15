using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;
using UnityEngine.SceneManagement;

public class HUDHandler : MonoBehaviour
{
    [SerializeField] private UIDocument uiDoc;

    public void InitGame(GameData data)
    {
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
        playButton.RegisterCallback<KeyDownEvent>(e => {HandlePlayClick();});

        Button returnButton = uiDoc.rootVisualElement.Q<Button>("Return");
        returnButton.RegisterCallback<ClickEvent>(e => {HandleReturnClick();});
        returnButton.RegisterCallback<KeyDownEvent>(e => {HandleReturnClick();});

        uiDoc.rootVisualElement.dataSource = data;
        Label scoreLabel = uiDoc.rootVisualElement.Q<Label>("HighScore");
        scoreLabel.SetBinding(nameof(Label.text), new DataBinding
        {
            dataSourcePath = new PropertyPath(nameof(GameData.HighScore)),
            bindingMode = BindingMode.ToTarget
        });
    }

        
    private void HandlePlayClick()
    {
        SceneManager.LoadScene("Game");
    }

    private void HandleReturnClick()
    {
        SceneManager.LoadScene("MainMenu");
    }

}
