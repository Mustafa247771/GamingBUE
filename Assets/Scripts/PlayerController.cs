using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour {

    private Animator anim => GetComponent<Animator>();
    private Rigidbody2D rb => GetComponent<Rigidbody2D>();

    public float moveSpeed; 
    public float jumpHeight; 

    public KeyCode Spacebar;  
    public KeyCode L;
    public KeyCode R;

    public Transform groundCheck; 
    public float groundCheckRadius;  
    public LayerMask whatIsGround; 
    private bool grounded; 

	void Start () {
    }
	
	void Update () {
        HandleState();
    }

    private void HandleState()
    {
        HandleAnimationParameter();
        
        
        if(Input.GetKeyDown(Spacebar) && grounded) 
        {
            JumpState();
        }
        if (Input.GetKey(R))
        {
            MoveRight();
        }
        if (Input.GetKey(L))
        {
            MoveLeft();
        }
       
    }

    void HandleAnimationParameter()
    {
        if(rb.velocity.x == 0 && rb.velocity.y == 0)
        {
            anim.SetBool("idle", true);
        }else
        {
            anim.SetBool("idle", false);
        }

        anim.SetFloat("xVelocity", Mathf.Abs(rb.velocity.x));
        anim.SetFloat("yVelocity", rb.velocity.y);
        anim.SetBool("grounded", grounded);

        if(rb.velocity.x !=0 && !grounded)
            anim.SetFloat("xVelocity", 0);
        
        
    }

    void FixedUpdate()
    {
        grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround); //this statement calculates when 
    }

    void MoveLeft()
    { 
        rb.velocity = new Vector2(-moveSpeed, rb.velocity.y); 
            

        if(GetComponent<SpriteRenderer>()!=null)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }           
        
    }
    
    void MoveRight()
    {      
        anim.SetBool("run", true);
        rb.velocity = new Vector2(moveSpeed, rb.velocity.y);

        if(GetComponent<SpriteRenderer>()!=null)
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }   
        
    }

    void JumpState()
    {
        anim.SetBool("grounded", false);
        rb.velocity = new Vector2(rb.velocity.x, jumpHeight); 
    }
}
