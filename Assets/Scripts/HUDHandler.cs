using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;

public class HUDHandler : MonoBehaviour
{
    [SerializeField] private UIDocument uiDoc;

    public void Init(GameData data)
    {
        uiDoc.rootVisualElement.dataSource = data;
        Label scoreLabel = uiDoc.rootVisualElement.Q<Label>("Score");
        scoreLabel.SetBinding(nameof(Label.text), new DataBinding
        {
            dataSourcePath = new PropertyPath(nameof(GameData.Score)),
            bindingMode = BindingMode.ToTarget
        });
        Label timeLabel = uiDoc.rootVisualElement.Q<Label>("Time");
        timeLabel.SetBinding(nameof(Label.text), new DataBinding
        {
            dataSourcePath = new PropertyPath(nameof(GameData.Time)),
            bindingMode = BindingMode.ToTarget
        });
    }
}
