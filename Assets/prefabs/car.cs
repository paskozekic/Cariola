using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class car : MonoBehaviour
{
    public Rigidbody rigid;
    public WheelCollider wheel1, wheel2, wheel3, wheel4;
    public float drivespeed, steerspeed;
    private KeyCode accelerate, brake, turnLeft, turnRight;
    private float motor, steer;
    public bool canMove = true;

    void Start()
    {
        accelerate = (KeyCode)PlayerPrefs.GetInt("Accelerate");
        brake = (KeyCode)PlayerPrefs.GetInt("Brake");
        turnLeft = (KeyCode)PlayerPrefs.GetInt("TurnLeft");
        turnRight = (KeyCode)PlayerPrefs.GetInt("TurnRight");
    }

    void Update()
    {
        if (Input.GetKey(accelerate) && canMove) motor = drivespeed;
        else if (Input.GetKey(brake) && canMove) motor = -1f * drivespeed;
        else motor = 0f;
        if (Input.GetKey(turnLeft) && canMove) steer = -1f;
        else if (Input.GetKey(turnRight) && canMove) steer = 1f;
        else steer = 0f;
    }

    void FixedUpdate()
    {
        wheel1.motorTorque = motor;
        wheel2.motorTorque = motor;
        wheel3.motorTorque = motor;
        wheel4.motorTorque = motor;
        wheel1.steerAngle = steerspeed * steer;
        wheel2.steerAngle = steerspeed * steer;

        /*wheel1.brakeTorque = brakeMotor;
        wheel2.brakeTorque = brakeMotor;
        wheel3.brakeTorque = brakeMotor;
        wheel4.brakeTorque = brakeMotor;*/
    }
}