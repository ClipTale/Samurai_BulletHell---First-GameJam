using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class enemyBulletShoot : MonoBehaviour
{
    [SerializeField] private GameObject _bullet;
    [SerializeField] private Transform _bulletPos;
    [SerializeField]private float _timeToShoot;
    [SerializeField]private float _fireRate;
    [SerializeField] private float _timeOfOrbs;
    [SerializeField] private bool _active = false;
    [SerializeField] private int _timerToStopShooting;
    [SerializeField] private GameObject[] _orbs;
    private int i;
    [SerializeField] private attacksScript timeGiver;
    private int ativar;
    
    // Start is called before the first frame update
    void Start()
    {
        ativar = -1;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (_active)
        {
            if (_timeOfOrbs >= 10)
            {
                _timeOfOrbs = 0;
                _active = false;
                _orbs[i].SetActive(false);
                if (ativar >= 5)
                {
                    ativar = 5;
                }
                else
                {
                    ativar += 2;
                }
                

            }
            _timeOfOrbs += Time.deltaTime;
        }
        else
        {
            if (_timeToShoot >= _fireRate)
            {
                if (_timerToStopShooting == 10)
                {
                    _active = true;
                    i = Random.Range(0, 2);
                    _orbs[i].SetActive(true);
                    _timerToStopShooting = 0;
                }
                FireBullet();
                _timeToShoot = 0;
                _timerToStopShooting += 1;
            }

            _timeToShoot += Time.deltaTime;
        }

        timeGiver.SpawnerActivate(ativar,_active);
        
    }

    
    void FireBullet()
    {
       Instantiate(_bullet, _bulletPos.position, Quaternion.identity);
    }
    
    
}
