using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    public Animator animator;
    public Transform groundCheckPosition;
    public SpriteRenderer spriteRenderer;

    private Rigidbody2D _rigidbody2D;
    private float _horizontalDirection;
    private bool _isGrounded;

    //sounds
    public AudioSource audioSource;
    public AudioClip jumpAudioClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        _horizontalDirection = Input.GetAxisRaw(axisName: "Horizontal");
        _rigidbody2D.linearVelocityX = _horizontalDirection * speed;
        Debug.Log(_horizontalDirection);
        animator.SetFloat("Movement", _rigidbody2D.linearVelocityX);

        if (_horizontalDirection != 0)
        {
            if (_horizontalDirection == -1)
            {
                spriteRenderer.flipX = true;
            }
            else
            {
                spriteRenderer.flipX = false;
            }

            if (Physics2D.OverlapCircle(groundCheckPosition.position, 0.5f, groundLayer))
            {
                _isGrounded = true;
            }
            else
            {
                _isGrounded = false;
            }
            animator.SetBool("IsJumping", !_isGrounded);

            transform.position = new Vector2(transform.position.x + _horizontalDirection * speed * Time.deltaTime, transform.position.y);

            if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && _isGrounded)
            {
                _rigidbody2D.AddForceY(jumpForce, ForceMode2D.Impulse);
                audioSource.clip = jumpAudioClip;
                audioSource.Play();
            }
        } 
    }

        private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(groundCheckPosition.position, groundCheckRadius);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "PlataformaenMovimiento") 
        {
            transform.parent = collision.transform;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "PlataformaenMovimiento") 
        {
            transform.parent = null;
        }
    }
}


