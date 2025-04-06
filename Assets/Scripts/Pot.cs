using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

namespace Zoomies
{
    public class Pot : MonoBehaviour
    {
        private const string ANIM_SOIL = "soilfx";
        private const string ANIM_BREAK = "pot_break";
        private const string ANIM_STATIC = "pot_static";

        [SerializeField] private Rigidbody2D body;   
        [SerializeField] private List<AudioClip> sounds;
        [SerializeField] private AudioSource audioSource; 
        [SerializeField] private VisualEffect vfx; // vfx not supported on WebGL build
        [SerializeField] private Animator animator;

        public bool Active{ get; private set;}
        private int score = 1;
        private bool hit;

        public void Reset()
        {
            hit = false;
            vfx.enabled = false;
            Active = false;
            body.constraints = RigidbodyConstraints2D.None;
            if (body.excludeLayers == LayerMask.GetMask(Constants.Layers.PLAYER)) 
            {
                body.excludeLayers -= LayerMask.GetMask(Constants.Layers.PLAYER);
            }
        }

        public void Init()
        {
            animator.enabled = true;
            animator.Play(ANIM_STATIC,0,0);          
            Active = true;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if(Active && (collision.gameObject.CompareTag(Constants.Tags.PLAYER) || collision.gameObject.CompareTag(Constants.Tags.POT)))
            {
                hit = true;
#if !UNITY_WEBGL
                vfx.enabled = true;
#else
                animator.Play(ANIM_SOIL,0,0);
#endif
            }
            if(Active && collision.gameObject.CompareTag(Constants.Tags.FLOOR))
            {
                GameManager.Instance.AddScore(score);
                Active = false;
                body.constraints = RigidbodyConstraints2D.FreezeRotation;
                body.excludeLayers += LayerMask.GetMask(Constants.Layers.PLAYER);
                var rng = Random.Range(0, sounds.Count);
                audioSource.PlayOneShot(sounds[rng]);
#if !UNITY_WEBGL
                vfx.enabled = true;
                vfx.Play();
#endif
                animator.Play(ANIM_BREAK,0,0);
            }
        }

        public void Move(Vector2 direction)
        {
            if (!hit || !Active) body.linearVelocity = direction;
        }
    }
}