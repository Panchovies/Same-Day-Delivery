using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Cryptography;
using System.Threading;
using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    AudioSource[] audioSources;
    [Header("Movement")]
    public GameObject stickObj;
    public float moveSpeed;

    public float groundDrag;

    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;
    public bool hasStick = true;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    public bool grounded;
    bool wallslide;
    bool bouncing = false;

    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    Rigidbody rb;

    public bool canMove = true;

    private void Start()
    {
        audioSources = GetComponents<AudioSource>();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        readyToJump = true;
    }

    private void Update()
    {
        MyInput();
        SpeedControl();

        // handle drag
        if (grounded)
            rb.drag = groundDrag;
        else
            rb.drag = 0;
    }

    private void FixedUpdate()
    {
        if(canMove){
            MovePlayer();
        }
        
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // when to jump
        if(Input.GetKey(jumpKey) && readyToJump && (grounded || wallslide))
        {
            readyToJump = false;

            Jump();

            Invoke(nameof(ResetJump), jumpCooldown);
        }

        if(Input.GetMouseButtonDown(0) && !grounded && !wallslide && stickObj != null && hasStick)
        {
            StartCoroutine(StickSwing());
        }
    }

    private void MovePlayer()
    {
        // calculate movement direction
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        // on ground
        if(grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);

        // in air
        else if(!grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
    }

    private void SpeedControl()
    {
        if(!bouncing){
            Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            // limit velocity if needed
            if(flatVel.magnitude > moveSpeed)
            {
                Vector3 limitedVel = flatVel.normalized * moveSpeed;
                rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
            }
        }else{
            Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            // limit velocity if needed
            if(flatVel.magnitude > 10)
            {
                Vector3 limitedVel = flatVel.normalized * 10;
                rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
            }
        }
    }

    private void Jump()
    {
        if(SFX.SFXOn){
            audioSources[0].Play();
        }
        // reset y velocity
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        grounded = false;
        float jumpvelo = jumpForce * new Vector3(rb.velocity.x, jumpForce, rb.velocity.z).normalized.y;
        rb.AddForce(new Vector3(0, jumpvelo, 0), ForceMode.Impulse);
    }
    private void ResetJump()
    {
        readyToJump = true;
    }

    // check what player is colliding with, change grounded and wallslide accordingly
    public void OnCollisionEnter(Collision collisionInfo)
    {
        GameObject otherObj = collisionInfo.gameObject;
        if(otherObj.layer == LayerMask.NameToLayer("whatIsGround")){
            grounded = true;
            wallslide = false;
            bouncing = false;
        }
        else if(grounded == false && otherObj.layer == LayerMask.NameToLayer("slideableWall"))
        {
            wallslide = true;
            bouncing = false;
            ResetJump();
        }
    }

    public void OnCollisionExit(Collision collisionInfo)
    {
        GameObject otherObj = collisionInfo.gameObject;
        if(otherObj.layer == LayerMask.NameToLayer("whatIsGround")){
            grounded = false;
        }
        else if(otherObj.layer == LayerMask.NameToLayer("slideableWall"))
        {
            wallslide = false;
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        GameObject otherObj = other.gameObject;
        if(otherObj.layer == LayerMask.NameToLayer("bouncePad"))
        {
            if(SFX.SFXOn)
            {
                audioSources[1].Play();
            }
            Bounce(otherObj.GetComponent<BounceMech>().GetBounce());
        }
    }

    public void Bounce(float bounceStrength = 2)
    {
        bouncing = true;
        if(Mathf.Abs(rb.velocity.y) < 5){
            rb.AddForce(new Vector3(rb.velocity.x, 5, rb.velocity.z) * bounceStrength, ForceMode.Impulse);
        }else{
            rb.AddForce(new Vector3(rb.velocity.x, -rb.velocity.y, rb.velocity.z) * bounceStrength, ForceMode.Impulse);
        }
    }

    private IEnumerator StickSwing()
    {
        hasStick = false;
        Vector3 startPos = Quaternion.Euler(0, transform.GetChild(1).rotation.eulerAngles.y + 90, 0) * new Vector3(0, 0, 1);
        Instantiate(stickObj, transform.position + startPos, Quaternion.LookRotation(startPos), transform.GetChild(1));
        if(SFX.SFXOn)
        {
            audioSources[2].Play();
        }
        yield return new WaitForSeconds(0.5f);
        hasStick = true;
        yield return null;
    }
}