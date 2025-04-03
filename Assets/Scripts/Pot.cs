using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class Pot : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;   
    [SerializeField] private List<AudioClip> sounds;
    [SerializeField] private AudioSource audioSource; 
    [SerializeField] private VisualEffect vfx; // vfx not supported on WebGL build

    public bool Active{ get; private set;}
    private int score = 1;
    private bool hit;

    private void Start()
    {
        Active = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(Active && (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Pot")))
        {
            hit = true;
            vfx.enabled = true;
        }
        if(Active && collision.gameObject.CompareTag("Floor"))
        {
            GameManager.Instance.AddScore(score);
            Active = false;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.excludeLayers = LayerMask.GetMask("Player");
            var rng = Random.Range(0, sounds.Count);
            audioSource.PlayOneShot(sounds[rng]);
            vfx.enabled = true;
            vfx.Play();
        }
    }

     public void Move(Vector2 direction)
    {
        if (!hit || !Active) body.linearVelocity = direction;
    }
}
