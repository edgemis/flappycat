using UnityEngine;

namespace Zoomies
{
    public class BgObject : MonoBehaviour
    {
        [SerializeField] private float speedScaler;
        [SerializeField] private float yPosition;

        private void Start()
        {
            transform.position = new Vector2(transform.position.x, yPosition);   
        }

        public void Move(Vector2 direction)
        {
            transform.Translate(direction * speedScaler * Time.deltaTime);
        }
    }
}