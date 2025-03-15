using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private UIDocument uiDoc;

    private void Awake()
    {
       Button playButton = uiDoc.rootVisualElement.Q<Button>("Play");
       playButton.RegisterCallback<ClickEvent>(e => {HandleplayClick();});
       playButton.RegisterCallback<KeyDownEvent>(e => {HandleplayClick();});                      
    }

    private void HandleplayClick()
    {
        SceneManager.LoadScene("Game");
    }

    private void OnDestroy()
    {

    }
}
