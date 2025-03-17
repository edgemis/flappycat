using System.Xml;
using UnityEngine;

public class Pillar : MonoBehaviour
{

    [SerializeField] private Rigidbody2D body;   
    [SerializeField] private Pot pot;  
    [SerializeField] private float heightVariance;

    void Start()
    {
        var rng = Random.Range(-heightVariance, heightVariance);
        transform.Translate(new Vector2(0, rng));      
    }

    public void Move(Vector2 direction)
    {
        //transform.Translate(direction);
        body.linearVelocity = direction;
        pot.Move(direction);
    }
}
