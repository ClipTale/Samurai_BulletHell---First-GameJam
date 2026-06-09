using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyShootingTest : MonoBehaviour
{
    enum SpawnerType { Straight, Spin }
    
    public GameObject _bullet;
    public float _bulletLife = 1f;
    public float _speed = 1f;
    
    [SerializeField] private SpawnerType _spawnerType;
    [SerializeField] private float _firingRate = 1f;


    private GameObject _spawnedBullet;
    private float _timer = 0f;



    // Update is called once per frame
    void Update()
    {
        _timer += Time.deltaTime;
        if(_spawnerType == SpawnerType.Spin) transform.eulerAngles = new Vector3(0f,0f,transform.eulerAngles.z+1f);
        if(_timer >= _firingRate) {
            Fire();
            _timer = 0;
        }
    }


    private void Fire() {
        if(_bullet) {
            _spawnedBullet = Instantiate(_bullet, transform.position, Quaternion.identity);
            _spawnedBullet.GetComponent<Bullet>()._speed = _speed;
            _spawnedBullet.GetComponent<Bullet>()._bulletLife = _bulletLife;
            _spawnedBullet.transform.rotation = transform.rotation;
        }
    }
}

