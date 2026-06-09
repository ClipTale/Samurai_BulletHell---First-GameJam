using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Bullet : MonoBehaviour
{
    public float _bulletLife = 1f;  
    public float _speed = 1f;
    private Vector2 _spawnPoint;
    private float _timer = 0f;
   


    
    void Start()
    {
        _spawnPoint = new Vector2(transform.position.x, transform.position.y);
        
    }


    
    void Update()
    {
        if(_timer > _bulletLife) Destroy(this.gameObject);
        _timer += Time.deltaTime;
        transform.position = Movement(_timer);
    }


    private Vector2 Movement(float timer) {
        
        float x = timer * _speed * transform.right.x;
        float y = timer * _speed * transform.right.y;
        return new Vector2(x+_spawnPoint.x, y+_spawnPoint.y);
    }
    void OnTriggerEnter2D(Collider2D collider2D)
    { 
        LifeSystem Player = collider2D.GetComponent<LifeSystem>(); 
        Player.TakeDamagePlayer();
        Destroy(gameObject);
        
    }

   
}

