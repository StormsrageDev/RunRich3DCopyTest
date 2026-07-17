using Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LinksLibrary : MonoBehaviour
{
    public static LinksLibrary instance;
    public PlayerController PlayerController;

    private void Awake()
    {
        instance = this;
    }
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
