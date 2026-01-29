using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AIController : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private GameObject[] waypoints;
    [SerializeField] private car vehicleController;

    [Header("Steering")]
    [SerializeField] private float lookAheadDistance = 3f;
    [SerializeField] private float steeringSmoothing = 5f;

    [Header("Stuck Detection")]
    [SerializeField] private float stuckCheckInterval = 2f; // Provjeri svake 2 sekunde
    [SerializeField] private float minSpeedToNotBeStuck = 0.5f; // Minimalna brzina da ne smatramo zaglavljenim

    private int currentWaypointIndex = 0;
    private float waypointReachDistance = 2f;

    private float steeringInput = 0f;
    private float targetSteeringInput = 0f;
    private float throttleInput = 1f;
    private float baseDriveSpeed = 200f;
    private float baseSteerSpeed = 40f;

    private Rigidbody vehicleRigidbody;
    private float stuckCheckTimer = 0f;
    private Vector3 lastPosition;

    private bool stunned = false;
    public float maxSpeed = 5f;
    private AudioSource engineSound;

    void Start()
    {
        if (agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }

        if (vehicleController == null)
        {
            vehicleController = GetComponent<car>();
        }

        vehicleRigidbody = GetComponent<Rigidbody>();

        if (vehicleController != null)
        {
            vehicleController.enabled = false;
            baseDriveSpeed = vehicleController.drivespeed;
            baseSteerSpeed = vehicleController.steerspeed;
        }

        if (agent != null)
        {
            agent.updatePosition = false;
            agent.updateRotation = false;
        }

        lastPosition = transform.position;

        if (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
        {
            agent.SetDestination(waypoints[0].transform.position);
        }

        engineSound = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            return;
        }

        stuckCheckTimer += Time.deltaTime;
        if (stuckCheckTimer >= stuckCheckInterval)
        {
            CheckIfStuck();
            stuckCheckTimer = 0f;
        }

        if (currentWaypointIndex < waypoints.Length && waypoints[currentWaypointIndex] != null)
        {
            if (!agent.pathPending && agent.remainingDistance < waypointReachDistance)
            {
                currentWaypointIndex++;

                if (currentWaypointIndex >= waypoints.Length)
                {
                    currentWaypointIndex = 0;
                }

                if (currentWaypointIndex < waypoints.Length && waypoints[currentWaypointIndex] != null)
                {
                    agent.SetDestination(waypoints[currentWaypointIndex].transform.position);
                }
            }
        }

        if (agent != null && agent.hasPath)
        {
            CalculateVehicleInput();
        }
    }

    void FixedUpdate()
    {
        ApplyVehicleInput();

        if (agent != null)
        {
            agent.nextPosition = transform.position;
        }

        lastPosition = transform.position;

        if (vehicleRigidbody.velocity.magnitude > maxSpeed)
        {
            vehicleRigidbody.velocity = vehicleRigidbody.velocity.normalized * maxSpeed;
        }
        //Debug.Log(vehicleRigidbody.velocity.magnitude);
    }

    void CheckIfStuck()
    {
        if (vehicleRigidbody == null || !agent.hasPath)
        {
            return;
        }

        float currentSpeed = vehicleRigidbody.velocity.magnitude;

        float distanceMoved = Vector3.Distance(transform.position, lastPosition);

        if (currentSpeed < minSpeedToNotBeStuck && throttleInput > 0.5f && distanceMoved < 0.1f)
        {
            ResetPositionAndRotation();
        }
    }

    void ResetPositionAndRotation()
    {
        if (agent == null || !agent.hasPath)
        {
            return;
        }

        Vector3 targetDirection = Vector3.zero;

        Vector3[] pathCorners = agent.path.corners;
        if (pathCorners.Length > 0)
        {
            targetDirection = (pathCorners[0] - transform.position).normalized;
        }
        else if (currentWaypointIndex < waypoints.Length && waypoints[currentWaypointIndex] != null)
        {
            targetDirection = (waypoints[currentWaypointIndex].transform.position - transform.position).normalized;
        }
        else
        {
            return;
        }

        if (targetDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Euler(0f, targetRotation.eulerAngles.y, 0f);

            if (vehicleRigidbody != null)
            {
                vehicleRigidbody.velocity = Vector3.zero;
                vehicleRigidbody.angularVelocity = Vector3.zero;
            }

            if (agent != null)
            {
                agent.nextPosition = transform.position;
                if (currentWaypointIndex < waypoints.Length && waypoints[currentWaypointIndex] != null)
                {
                    agent.SetDestination(waypoints[currentWaypointIndex].transform.position);
                }
            }
        }
    }

    void CalculateVehicleInput()
    {
        if (!agent.hasPath)
        {
            throttleInput = 0f;
            targetSteeringInput = 0f;
            return;
        }

        Vector3 targetPoint = GetLookAheadPoint(lookAheadDistance);
        Vector3 direction = (targetPoint - transform.position).normalized;

        Vector3 forward = transform.forward;
        float angle = Vector3.SignedAngle(forward, direction, Vector3.up);

        targetSteeringInput = Mathf.Clamp(angle / 45f, -1f, 1f);
        steeringInput = Mathf.Lerp(steeringInput, targetSteeringInput, steeringSmoothing * Time.deltaTime);

        targetPoint = GetLookAheadPoint(lookAheadDistance * 4);
        direction = (targetPoint - transform.position).normalized;

        forward = transform.forward;
        angle = Vector3.SignedAngle(forward, direction, Vector3.up);

        targetSteeringInput = Mathf.Clamp(angle / 45f, -1f, 1f);

        float magnitude = Vector3.Magnitude(vehicleRigidbody.velocity);
        if (magnitude < 2f) throttleInput = 1f;
        else throttleInput = 1f - Mathf.Abs(steeringInput - targetSteeringInput) * Mathf.Pow(2f, magnitude - 2f);
        //Debug.Log("Steer: " + steeringInput + ", break: " + targetSteeringInput);
        //Debug.Log(magnitude);
        engineSound.pitch = magnitude / 2f;
    }

    Vector3 GetLookAheadPoint(float lookAheadDist)
    {
        if (!agent.hasPath)
        {
            return transform.position + transform.forward;
        }

        Vector3[] pathCorners = agent.path.corners;

        if (pathCorners.Length == 0)
        {
            return agent.destination;
        }

        float distanceTraveled = 0f;
        Vector3 previousPoint = transform.position;

        for (int i = 0; i < pathCorners.Length; i++)
        {
            float segmentDistance = Vector3.Distance(previousPoint, pathCorners[i]);

            if (distanceTraveled + segmentDistance >= lookAheadDist)
            {
                float t = (lookAheadDist - distanceTraveled) / segmentDistance;
                return Vector3.Lerp(previousPoint, pathCorners[i], t);
            }

            distanceTraveled += segmentDistance;
            previousPoint = pathCorners[i];
        }

        return agent.destination;
    }

    void ApplyVehicleInput()
    {
        WheelCollider wheel1 = null;
        WheelCollider wheel2 = null;
        WheelCollider wheel3 = null;
        WheelCollider wheel4 = null;
        float drivespeed = baseDriveSpeed;
        float steerspeed = baseSteerSpeed;

        if (vehicleController != null)
        {
            wheel1 = vehicleController.wheel1;
            wheel2 = vehicleController.wheel2;
            wheel3 = vehicleController.wheel3;
            wheel4 = vehicleController.wheel4;
        }

        if (wheel1 == null || wheel2 == null || wheel3 == null || wheel4 == null)
        {
            WheelCollider[] wheels = GetComponentsInChildren<WheelCollider>();
            if (wheels.Length >= 4)
            {
                wheel1 = wheels[0];
                wheel2 = wheels[1];
                wheel3 = wheels[2];
                wheel4 = wheels[3];
            }
        }

        if (wheel1 != null && wheel2 != null && wheel3 != null && wheel4 != null)
        {
            float motor = throttleInput * drivespeed;
            wheel1.motorTorque = motor;
            wheel2.motorTorque = motor;
            wheel3.motorTorque = motor;
            wheel4.motorTorque = motor;

            wheel1.steerAngle = steerspeed * steeringInput;
            wheel2.steerAngle = steerspeed * steeringInput;

            if (throttleInput == 0 || stunned)
            {
                wheel1.brakeTorque = 5000;
                wheel2.brakeTorque = 5000;
                wheel3.brakeTorque = 5000;
                wheel4.brakeTorque = 5000;
            }
            else
            {
                wheel1.brakeTorque = 0;
                wheel2.brakeTorque = 0;
                wheel3.brakeTorque = 0;
                wheel4.brakeTorque = 0;
            }
        }
    }

    public void Stun()
    {
        stunned = true;
        StartCoroutine(StunEnd());
    }

    public void Turbo()
    {
        baseDriveSpeed *= 2;
        maxSpeed *= 2;
        StartCoroutine(TurboEnd());
    }

    IEnumerator StunEnd()
    {
        yield return new WaitForSeconds(2f);
        stunned = false;
    }

    IEnumerator TurboEnd()
    {
        yield return new WaitForSeconds(5f);
        baseDriveSpeed /= 2f;
        maxSpeed /= 2;
    }
}
