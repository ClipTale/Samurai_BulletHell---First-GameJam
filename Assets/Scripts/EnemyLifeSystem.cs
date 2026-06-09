using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class EnemyLifeSystem : MonoBehaviour
{
    [SerializeField] private Slider _slider;

    [SerializeField] public float health;

    [SerializeField] public float maxHealth;

    [SerializeField] private HealthBarScript healthBar;

    private Animator _anim;

    [SerializeField]private float _waitToDamange;

    [SerializeField]private float _timer;
    // Start is called before the first frame update

    private void Awake()
    {
        maxHealth = 5;
        healthBar = GetComponentInChildren<HealthBarScript>();
        healthBar.UpdateEnemyHealthBar(health, maxHealth);
        _anim = GetComponent<Animator>();
    }

    void Start()
    {
        
        health = maxHealth;
        healthBar.UpdateEnemyHealthBar(health, maxHealth);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            Destroy(gameObject);
            SceneManager.LoadScene("VictoryScreen");
        }
        healthBar.UpdateEnemyHealthBar(health, maxHealth);
        _waitToDamange += Time.deltaTime;
    }
    
    public void TakeDamageEnemy()
    {
        if (_waitToDamange >= _timer)
        {
            _waitToDamange = 0;
            health -= 1;
            healthBar.UpdateEnemyHealthBar(health, maxHealth);
            _anim.SetTrigger("Hurt");
        }

        

    }
    
}
