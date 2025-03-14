using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float jumpForce;
    [SerializeField] private float potBoost;
    [SerializeField] private Rigidbody2D body;   
    [SerializeField] private AudioSource audio;  
    [SerializeField] private AudioClip jumpSfx;
    [SerializeField] private AudioClip meowSfx;

    private InputAction jumpAction;

    void Start()
    {
        jumpAction = InputSystem.actions.FindAction("Jump");
        Jump();
    }

    private void Jump()
    {
        body.linearVelocity = new Vector2(0, jumpForce);
        audio.PlayOneShot(jumpSfx);
            //body.linearVelocity = new Vector2(0.1f, jumpForce);
    }

    public void Meow()
    {
        audio.PlayOneShot(meowSfx);        
    }

    void Update()
    {
        if (jumpAction.triggered) Jump();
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
