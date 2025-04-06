using UnityEngine;

namespace Zoomies
{
    public class Pillar : MonoBehaviour
    {

        [SerializeField] private Rigidbody2D body;   
        [SerializeField] private Pot pot;  
        [SerializeField] private float heightVariance;

        public Vector2 GetPosition()
        {
            return body.transform.position;
        }

        void Start()
        {
            var rng = Random.Range(-heightVariance, heightVariance);
            transform.Translate(new Vector2(0, rng));      
        }

        public void Move(Vector2 direction)
        {
            body.linearVelocity = direction;
            pot.Move(direction);
        }
    }
}