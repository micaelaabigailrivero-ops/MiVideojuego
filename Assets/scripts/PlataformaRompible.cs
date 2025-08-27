using UnityEngine;

public class PlataformaRompible : MonoBehaviour
{
    bool _breaking; //Si es true significa que me estoy rompiendo.
    bool _restoring; //Si es true significa que la palataforma se esta recuperando.

    float _breakingTimer;
    float _restoringTimer;

    public float timeToBreak;
    public float timeToRestore;

    SpriteRenderer _spriteRenderer;
    BoxCollider2D _boxCollider;

    Animator _animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
     private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _boxCollider = GetComponent<BoxCollider2D>();

        _animator = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
       PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();

        if (player != null)
        {
            //Significa que choque con el player y tengo que empezar a contar el tiempo y luego eliminarme.
            _breaking = true;
            _animator.SetTrigger("StartDestroy");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) 
        {
            _animator.SetTrigger("StartDestroy");
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (_breaking)
        {
            _breakingTimer = _breakingTimer + Time.deltaTime;
        }

        if (_restoring)
        {
            _restoringTimer = _restoringTimer + Time.deltaTime;
        }

        if (_breakingTimer >= timeToBreak)
        {
            _spriteRenderer.enabled = false;
            _boxCollider.enabled = false;
            _restoring = true;
            _breaking = false;
            _breakingTimer = 0;
        }

        if (_restoringTimer >= timeToRestore)
        {
            _spriteRenderer.enabled = true;
            _boxCollider.enabled = true;
            _restoring = false;
            _restoringTimer = 0;

            _animator.SetTrigger("Restore");
        }

        Debug.Log("BreakingTimer: " + _breakingTimer + " ||| RestoringTimer: " + _restoringTimer);
    }
}
