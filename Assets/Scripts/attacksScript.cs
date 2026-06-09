using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class attacksScript : MonoBehaviour
{
    [SerializeField] private GameObject[] _Spawners;

    public void SpawnerActivate(int ativar, bool ativo)
    {
        if (!ativo)
        {
            for (int i = 0; i < 30; i++)
            {
                _Spawners[ativar].SetActive(true);
                _Spawners[ativar - i].SetActive(true);
            }
            
        }
        else
        {
            for (int i = 0; i < 30; i++)
            {
                _Spawners[ativar].SetActive(false);
                _Spawners[ativar - i].SetActive(false);
            }
            
            
        }
    }
}
