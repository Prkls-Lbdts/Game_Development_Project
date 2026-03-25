using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[AddComponentMenu("Control Script/FPSInput")]

public class FPSInput : MonoBehaviour
{
    private CharacterController charController;

    public float speed = 8.0f;
    public float gravity = -9.8f;
    public float jumpSpeed;
    public int jmpCount;
    

    void Start()
    {
        charController = GetComponent<CharacterController>();
        jumpSpeed = 0.0f;
        jmpCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        float deltaX = Input.GetAxis("Horizontal") * speed;
        float deltaZ = Input.GetAxis("Vertical") * speed;

        if(Input.GetButtonDown("Jump") && jmpCount < 2){
            jumpSpeed = 60.0f;
            jmpCount++;
        }

        float deltaY = jumpSpeed + gravity;

        Vector3 movement = new Vector3(deltaX, deltaY, deltaZ);
        movement = Vector3.ClampMagnitude(movement, speed);

        movement = transform.TransformDirection(movement);
        movement *= Time.deltaTime;

        charController.Move(movement);
        
        if(jumpSpeed > 0){
            jumpSpeed -= 0.9f;
            jumpSpeed = Mathf.Clamp(jumpSpeed, 0.0f, 60.0f);
        }

        if(charController.isGrounded){
            jmpCount = 0;
        }
        
    }
}
