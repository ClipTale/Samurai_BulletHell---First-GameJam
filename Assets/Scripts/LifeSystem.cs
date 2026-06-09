using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LifeSystem : MonoBehaviour
{
    [SerializeField] public int health;

    [SerializeField] private int numOfHearts;

    [SerializeField] private Image[] hearts;

    [SerializeField] private Sprite fullHeart;

    [SerializeField] private Sprite emptyHeart;
    
    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            SceneManager.LoadScene("DeathScreen");
        }
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < health)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
            if (i < numOfHearts)
            {
                hearts[i].enabled = true;
            }
            else
            {
                hearts[i].enabled = false;
            }
        }
    }
    public void TakeDamagePlayer()
    {
        health -= 1;
        anim.SetTrigger("TakeHit");
    }
}
