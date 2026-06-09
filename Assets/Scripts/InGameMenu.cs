using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InGameMenu : MonoBehaviour
{
    [SerializeField] private GameObject _MenuUI;
    

    private bool _isActive;

    // Start is called before the first frame update
    void Start()
    {
        _isActive = false;
       
    }

    // Update is called once per frame
    void Update()
    {
       EscKey();
    }

    void EscKey()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !_isActive)
        {
            Pause();
            _MenuUI.SetActive(true);
            _isActive = true;
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && _isActive)
        {
            _MenuUI.SetActive(false); 
            _isActive = false;
            Resume();

        }
    }

    void Resume()
    {
        Time.timeScale = 1f;
    }

    void Pause()
    {
        Time.timeScale = 0f;
    }
   
}
