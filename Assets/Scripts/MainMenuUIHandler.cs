using UnityEngine;
using UnityEngine.UIElements;
using Unity.Properties;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class MainMenuUIHandler : MonoBehaviour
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
        
    public void HandlePlayClick()
    {
        SceneManager.LoadScene("Game");
    }
}
