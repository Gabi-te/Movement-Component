using UnityEngine;
using System.Collections;


public class PlayerMovement : MonoBehaviour
{
    public float MoveSpeed = 5f; //player speed
    
    private Rigidbody RB;
    
    public Vector3 jump; 
    public float jumpForce = 2.0f; //power of jump
    public bool isGrounded;

    

    void Start()
    {
        RB = GetComponent<Rigidbody>(); // rigidbody
        jump = new Vector3(0.0f, 2.0f, 0.0f);
    }

    void OnCollisionStay()
    {
        isGrounded = true;
    }


    void Update() // keeps in check if the player is pressing any keys
    {
        

        if(Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            RB.AddForce(jump * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }



    }

     void FixedUpdate() // activating the physics in the game
    {

        Vector3 Movement = new Vector3(
            Input.GetAxis("Horizontal"),
            0f,
            Input.GetAxis("Vertical")
        );

        RB.MovePosition(RB.position + Movement * MoveSpeed * Time.fixedDeltaTime);
    }
    
}

