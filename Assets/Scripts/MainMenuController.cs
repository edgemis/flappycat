using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private UIHandler uiHandler;

    private void Awake()
    {
       uiHandler.InitMainMenu();                
    }

    private void OnDestroy()
    {

    }
}
