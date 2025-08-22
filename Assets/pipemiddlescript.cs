using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class pipemiddlescript : MonoBehaviour
{

    public logicscript logic;
    void Start()
    {
        logic=GameObject.FindGameObjectWithTag("Logic").GetComponent<logicscript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // here we connected the pipe middle script to logic script in run time with the main line jo yeh kar rha hh wohh in pipemiddlescript(line 12)
         if (logic != null)
    {
        logic.addscore();
    }
    else
    {
        Debug.LogError("Logic reference is null. Ensure the Logic GameObject is set up correctly.");
    }
    }
}
