using UnityEngine;

namespace Zoomies
{
    public class AudioPlayer : MonoBehaviour
    {
        [SerializeField] private AudioSource source;

        public static AudioPlayer Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) 
            { 
                Destroy(this); 
            } 
            else 
            { 
                Instance = this; 
            } 
            DontDestroyOnLoad(this.gameObject);  
        }

        public void Play()
        {
            source.Play();
        }
    }
}