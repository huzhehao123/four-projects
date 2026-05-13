using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using System;
using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    public GameObject[] Prefabs;
    private int Prefab=-1;
    private GameObject Instance;
    public Transform EffectPos;
    void Start ()
    {
		Counter();
    }


    public void Counter()
    {
        Prefab += 1;
        if (Prefab > Prefabs.Length - 1)
        {
            Prefab = 0;
        }
        else if (Prefab < 0)
        {
            Prefab = Prefabs.Length - 1;
        }
        if (Instance != null) Destroy(Instance);
        {
            Instance = Instantiate(Prefabs[Prefab],EffectPos);
        }
    }
}
