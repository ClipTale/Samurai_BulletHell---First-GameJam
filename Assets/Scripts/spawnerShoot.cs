using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnerShoot : MonoBehaviour
{
    [SerializeField] float _destroyTime;
    [SerializeField] private GameObject _player;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private float _force;
    


    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _player = GameObject.FindGameObjectWithTag("Player");
        Destroy(gameObject, _destroyTime);
        Vector3 direction = _player.transform.position - transform.position;
        _rb.linearVelocity = new Vector2(direction.x, direction.y).normalized * _force;
    }
    
   
    void OnTriggerEnter2D(Collider2D collider2D)
    { 
        LifeSystem Player = collider2D.GetComponent<LifeSystem>(); 
        Player.TakeDamagePlayer();
        Destroy(gameObject);
        
        if (collider2D.CompareTag("parede"))
        {
            Destroy(gameObject);
        }
    }
    
}
