using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarScript : MonoBehaviour
{
    [SerializeField] Slider _slider;
    
    void Update()
    {
        
    }
    public void UpdateEnemyHealthBar(float _currentValue, float _maxValue)
    {
        _slider.value = _currentValue / _maxValue;
    }
}
