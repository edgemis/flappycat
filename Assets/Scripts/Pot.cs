using System.Collections.Generic;
using UnityEngine;

public class Pot : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;   
    [SerializeField] private List<AudioClip> sounds;
    [SerializeField] private AudioSource audio; 

    public bool Active{ get; private set;}
    private int score = 1;
    private bool hit;

    private void Start()
    {
        Active = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(Active && collision.gameObject.CompareTag("Player"))
        {
            hit = true;
        }
        if(Active && collision.gameObject.CompareTag("Floor"))
        {
            GameManager.Instance.AddScore(score);
            Active = false;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.excludeLayers = LayerMask.GetMask("Player");
            var rng = Random.Range(0, sounds.Count);
            audio.PlayOneShot(sounds[rng]);
             //ollision.gameObject.GetComponent<AudioSource>().Play();
        }
    }

     public void Move(Vector2 direction)
    {
        if (!hit || !Active) body.linearVelocity = direction;
    }
}
