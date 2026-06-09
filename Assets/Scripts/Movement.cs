using System;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] float _speed;

    [SerializeField] float _jumpForce;

    private float _moveHorizontal;

    private bool _isFacingRight;

    [SerializeField] bool _canDash;
    

    [SerializeField] Rigidbody2D _RB;

    [SerializeField] Transform _groundCheck;

    [SerializeField] LayerMask _ground;

    [SerializeField] bool _collided;

    private Animator anim;
    
    // Permite Animar o Jogador
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }


    // Update is called once per frame
    void Update()
    {
        if (_canDash == false && _collided)
        {
            _collided = false;
            _canDash = true;
            
        }
        

        //controlos basicos de andar para a esquerda e direita
        _moveHorizontal = Input.GetAxis("Horizontal");
        //chama a funçao direction
        Direction();
        //faz com que se o personagem estiver no chao possa saltar
        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            _RB.linearVelocity = new Vector2(_RB.linearVelocity.x, _jumpForce);
            anim.SetTrigger("Jump");
        }
        else
        {
            anim.SetBool("Grounded", IsGrounded());
        }
        
        anim.SetBool("Run", _moveHorizontal != 0);

        if (Input.GetButtonDown("Fire1") && _canDash)
        {
            _RB.linearVelocity = new Vector2(_RB.linearVelocity.x, _jumpForce);
            _canDash = false; 
            
        }

    }

    void FixedUpdate()
    {
        _RB.linearVelocity = new Vector2(_moveHorizontal * _speed, _RB.linearVelocity.y);
    }

    void Direction()
    {
        //este if é para saber em que direçao estamos a olhar
        if (_isFacingRight && _moveHorizontal > 0f || !_isFacingRight && _moveHorizontal < 0f)
        {
            _isFacingRight = !_isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;

        }


    }

    //funçao para verificar se estamos no chao
    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(_groundCheck.position, 0.2f, _ground);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("orbHit"))
        {
            _collided = true;
        }

        if (other.CompareTag("Enemy"))
        {
            EnemyLifeSystem Enemy = other.GetComponent<EnemyLifeSystem>(); 
            Enemy.TakeDamageEnemy();
            anim.SetTrigger("Attack");
        }
    }

}
