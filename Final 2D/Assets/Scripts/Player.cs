using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;
    
    [SerializeField] private float _attackCooldown;
    private float _attackTime = 0.0f;

    private bool _facingLeft;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 

    // ------------------------------------------------------------------------
    private void Update()
    {
        // Detects input for left and right movement
        _rigidbody.linearVelocity = new Vector2(Input.GetAxis("Horizontal") * _speed, _rigidbody.linearVelocity.y);
        
            _attackTime -= Time.deltaTime;
        if (Input.GetKey(KeyCode.W) && _isGrounded || (Input.GetKey(KeyCode.UpArrow) && _isGrounded))
        {
            _isGrounded = false;
            
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jump);
            
        }

         // Change character facing 
        if (Input.GetAxis("Horizontal") < 0 && !_facingLeft)
        {
            _spriteRenderer.flipX = true;
            _facingLeft = true;
        }
        else if (Input.GetAxis("Horizontal") > 0 && _facingLeft)
        {
            _spriteRenderer.flipX = false;
            _facingLeft = false;
        }
        

        if (Input.GetKey(KeyCode.Space) && _attackTime <= 0.0f)
        {
            Kick();
            _attackTime = 1.5f;
            //gameObject.GetComponent<KickAttack>().enabled = false;
        }

        // Set animation state parameters
        _animator.SetBool("IsWalking", _rigidbody.linearVelocity.x != 0.0f);
        if (_isGrounded == false)
        {
            _animator.SetTrigger("Jump");
        }
        

        // // Not mentioned in the instructions but I am allowing the player to move upward through platforms
        // if ( _isGrounded == false && _rigidbody.linearVelocity.y > 0)
        // {
        //     gameObject.GetComponent<CapsuleCollider2D>().enabled = false;
            

        // } else
        // {
        //     gameObject.GetComponent<CapsuleCollider2D>().enabled = true;
        // }
    }

    private void Kick()
    {
        // Set animation parameter.
        // Either activate left or right kick based on character facing
        _attackTime = _attackCooldown;
        _animator.SetTrigger("Kick");
        

        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
            

        } else
        {
            _kickRight.SetActive(true);
        }
        
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
      private void OnCollisionEnter2D(Collision2D collision)
    {
        string tag = collision.gameObject.tag;
        if (tag.Equals("Ground") || tag.Equals("Platform"))
        {
            _isGrounded = true;
        }

       // if (tag.Equals("Kickable") && (_kickLeft.activeSelf || _kickRight.activeSelf))        
       // {
            
       // }
    }

}
