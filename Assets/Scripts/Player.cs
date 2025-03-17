using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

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

    void Start()
    {
        jumpAction = InputSystem.actions.FindAction("Jump");
        Jump();
    }

    public void Jump()
    {
        //if (EventSystem.current.IsPointerOverGameObject()) return;
        //if (Time.timeScale == 0) return;
        body.linearVelocity = new Vector2(0, jumpForce);
        audioSource.PlayOneShot(jumpSfx);
    }

    public void Meow()
    {
        audioSource.PlayOneShot(meowSfx);        
    }

    void Update()
    {
        if (!active || GameManager.Instance.Paused) return;
        if (jumpAction.triggered) Jump();
    }

    public void SetActive(bool on)
    {
        active = on;
    }

    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Pot"))
        {
            if(collision.gameObject.GetComponent<Pot>() != null && collision.gameObject.GetComponent<Pot>().Active)
            {
                body.AddForce(new Vector2(potBoost,0), ForceMode2D.Impulse);
            }
        }
    }
}
