using UnityEngine;

namespace Zoomies
{
    public class Pillar : MonoBehaviour
    {

        [SerializeField] private Rigidbody2D body;   
        [SerializeField] private Pot pot;  
        [SerializeField] private float heightVariance;
        [SerializeField] private Vector2 pillarPosition;
        [SerializeField] private Vector2 potPosition;

        public Vector2 GetPosition()
        {
            return body.transform.position;
        }

        public void Reset()
        {
            pot.Reset();
            pot.transform.rotation = new Quaternion();
            pot.transform.localPosition = potPosition;  
            body.transform.localPosition = pillarPosition; 
            gameObject.SetActive(false);   
        }

        public void Init(Vector2 position)
        {
            gameObject.SetActive(true);
            transform.position = position;
            var rng = Random.Range(-heightVariance, heightVariance);
            transform.Translate(new Vector2(0, rng));   
            pot.Init();   
        }

        public void Move(Vector2 direction)
        {
            body.linearVelocity = direction;
            pot.Move(direction);
        }
    }
}