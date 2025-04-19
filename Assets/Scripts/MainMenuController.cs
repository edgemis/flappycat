using UnityEngine;
using System.Collections.Generic;

namespace Zoomies
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private MainMenuUIHandler uiHandler;
        [SerializeField] private Transform spawnArea;
        [SerializeField] private Transform destroyArea;
        [SerializeField] private float speed;
        [SerializeField] private List<BgObject> bgObjects;
        [SerializeField] private List<Pillar> pillars;

        private Vector2 direction = new Vector2(-1,0);

        private void Awake()
        {
            uiHandler.InitMainMenu(PlayerPrefs.GetInt(Constants.Prefs.HIGHSCORE));                  
        }

        private void Start()
        {
           BackendAPI.Instance.GetLeaderboard();  
        }

        void Update()
        {
            foreach (var obj in bgObjects)
            {
                obj.Move(direction * speed);
                if (obj.transform.position.x < destroyArea.position.x) obj.transform.position = new Vector2(spawnArea.position.x, obj.transform.position.y);   
            }

            foreach (var pillar in pillars)
            {
                pillar.transform.Translate(direction * Time.deltaTime);
                if (pillar.transform.position.x < destroyArea.position.x)  pillar.transform.position = new Vector2(spawnArea.position.x, pillar.transform.position.y);   
            }
        }
    }
}
