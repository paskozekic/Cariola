using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class car : MonoBehaviour
{
    public Rigidbody rigid;
    public WheelCollider wheel1, wheel2, wheel3, wheel4;
    public float drivespeed, steerspeed, maxSpeed = 5f;
    private KeyCode accelerate, brake, turnLeft, turnRight;
    private float motor, steer;
    public bool canMove = true, stunned = false;
    private AudioSource engineSound;

    void Start()
    {
        accelerate = (KeyCode)PlayerPrefs.GetInt("Accelerate");
        brake = (KeyCode)PlayerPrefs.GetInt("Brake");
        turnLeft = (KeyCode)PlayerPrefs.GetInt("TurnLeft");
        turnRight = (KeyCode)PlayerPrefs.GetInt("TurnRight");
        engineSound = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKey(accelerate) && canMove) motor = drivespeed;
        else if (Input.GetKey(brake) && canMove) motor = -1f * drivespeed;
        else motor = 0f;
        if (Input.GetKey(turnLeft) && canMove) steer = -1f;
        else if (Input.GetKey(turnRight) && canMove) steer = 1f;
        else steer = 0f;
        engineSound.pitch = rigid.velocity.magnitude / 2f;
    }

    void FixedUpdate()
    {
        wheel1.motorTorque = motor;
        wheel2.motorTorque = motor;
        wheel3.motorTorque = motor;
        wheel4.motorTorque = motor;
        wheel1.steerAngle = steerspeed * steer;
        wheel2.steerAngle = steerspeed * steer;

        if (stunned)
        {
            wheel1.brakeTorque = 5000f;
            wheel2.brakeTorque = 5000f;
            wheel3.brakeTorque = 5000f;
            wheel4.brakeTorque = 5000f;
        }
        else
        {
            wheel1.brakeTorque = 0f;
            wheel2.brakeTorque = 0f;
            wheel3.brakeTorque = 0f;
            wheel4.brakeTorque = 0f;
        }

        if (rigid.velocity.magnitude > maxSpeed)
        {
            rigid.velocity = rigid.velocity.normalized * maxSpeed;
        }
    }
}