using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public logicscript logic;
    public bool birdIsAlive=true;

    void Start()
    {
        gameObject.name = "bob";
        logic=GameObject.FindGameObjectWithTag("Logic").GetComponent<logicscript>();
        myRigidbody = GetComponent<Rigidbody2D>();
        if (myRigidbody == null)
        {
            Debug.LogError("Rigidbody2D is missing from this GameObject!");
        }
    }

    void Update()
    {
        if (myRigidbody != null)
        {
            if (Input.GetKeyDown(KeyCode.Space)==true && birdIsAlive==true)
            {
                myRigidbody.linearVelocity = Vector2.up * flapStrength; // No conflict now
            }
        }
    } // Closing Update method
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        birdIsAlive=false;

    }

} // Closing BirdScript class
