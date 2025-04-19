using UnityEngine;
using UnityEngine.UIElements;
using Unity.Mathematics;
using UnityEngine.InputSystem;

namespace Zoomies
{
    public class LeaderboardsUIHandler : MonoBehaviour
    {
        private const string RANKINGS_CONTAINER = "Rankings";
        private const string BUTTON_RETURN = "LeaderboardsButton";

        [SerializeField] private UIDocument uiDoc;

        private Button returnButton;
        private InputAction backAction;

        private void OnEnable()
        {
            backAction = InputSystem.actions.FindAction(Constants.Actions.BACK);
            returnButton = uiDoc.rootVisualElement.Q<Button>(BUTTON_RETURN);
            returnButton.RegisterCallback<ClickEvent>(e => {HandleReturnClick();});
            returnButton.RegisterCallback<NavigationSubmitEvent>(e => {HandleReturnClick();});

            var scoresContainer = uiDoc.rootVisualElement.Q<VisualElement>(RANKINGS_CONTAINER);
            var scores = BackendAPI.Instance.Scores;
            for(int i =  0; i < math.min(scores.Count,20); i++)
            {
                var scoreItem = new ScoreItem(scores[i].Name, scores[i].Score, i+1);
                scoresContainer.Add(scoreItem); 
            }
        }

        private void HandleReturnClick()
        {
            gameObject.SetActive(false);
        }

        private void Update()
        {    
            if (backAction.triggered) HandleReturnClick();
        }
    }
}
