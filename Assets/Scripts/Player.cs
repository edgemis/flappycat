using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

namespace Zoomies
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private float jumpForce;
        [SerializeField] private float potBoost;
        [SerializeField] private Rigidbody2D body;   
        [SerializeField] private AudioSource audioSource;  
        [SerializeField] private AudioClip jumpSfx;
        [SerializeField] private AudioClip meowSfx;

        private InputAction jumpAction;
        private bool active;

        public Vector2 GetPosition()
        {
            return body.transform.position;
        }

        private void Start()
        {
            jumpAction = InputSystem.actions.FindAction(Constants.Actions.JUMP);
            StartCoroutine(Jump());
        }

        public IEnumerator Jump()
        {
            // let pause status register first
            yield return new WaitForEndOfFrame(); 
            if (!GameManager.Instance.Paused)
            {
                body.linearVelocity = new Vector2(0, jumpForce);
                audioSource.PlayOneShot(jumpSfx);
            }
        }

        void Update()
        {
            if (!active || GameManager.Instance.Paused) return;
            if (jumpAction.triggered) 
            {
            StartCoroutine(Jump());
            }
        }

        public void Meow()
        {
            audioSource.PlayOneShot(meowSfx);        
        }

        public void SetActive(bool on)
        {
            active = on;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if(collision.gameObject.CompareTag(Constants.Tags.POT))
            {
                if(collision.gameObject.GetComponent<Pot>() != null && collision.gameObject.GetComponent<Pot>().Active)
                {
                    body.AddForce(new Vector2(potBoost,0), ForceMode2D.Impulse);
                }
            }
        }
    }
}
