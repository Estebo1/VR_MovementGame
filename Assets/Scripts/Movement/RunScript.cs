using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class RunScript : MonoBehaviour
{
    [SerializeField] private TutorialController tutorialController;
    [SerializeField] private CharacterController body;
    [SerializeField] private GameObject leftHand;
    [SerializeField] private GameObject rightHand;
    [SerializeField] private SpeedParticleScript particleScript;
    private Camera mainCamera;
    [SerializeField] private float speed = 0f;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private Vector3 moveDirection;
    [SerializeField] private float acceleration = 2f;
    [SerializeField] private float deceleration = 4f;
    [SerializeField] private float walkingSpeed = 2f;
    [SerializeField] private float runningSpeed = 5f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float walkingDistance = 0.07f;
    [SerializeField] private float runningDistance = 0.1f;
    [SerializeField] private float sprintDistance = 0.12f;

    [Header("Boost Settings")]
    [SerializeField] private float boostSpeed = 16f; 
    [SerializeField] private float boostDuration = 2f;
    private bool isBoosting = false;
    private Coroutine boostCoroutine;

    private Vector3 rightCurrentPos;
    private Vector3 leftCurrentPos;
    private Vector3 rightPrevPos;
    private Vector3 leftPrevPos;
    public bool IsBoosting => isBoosting;
    public float CurrentSpeed => speed;

    private void Start()
    {
        mainCamera = Camera.main;

        rightPrevPos = rightHand.transform.localPosition;
        leftPrevPos = leftHand.transform.localPosition;
        moveDirection = Vector3.ProjectOnPlane(mainCamera.transform.forward,Vector3.up).normalized;
    }

    private void Update()
    {
        if (tutorialController != null && tutorialController.IsTutorialActive) return;

        rightCurrentPos = rightHand.transform.localPosition;
        leftCurrentPos = leftHand.transform.localPosition;
        bool isMoving = CalculateMoveHands();

        if (isMoving || isBoosting)
        {
            Vector3 cameraForward = Vector3.ProjectOnPlane(
                mainCamera.transform.forward,
                Vector3.up
            );

            if (cameraForward.sqrMagnitude > 0.001f)
            {
                moveDirection = cameraForward.normalized;
            }
        }

        if (isBoosting)
        {
            speed = boostSpeed;
            if (particleScript != null) particleScript.FastSpeedParticles();
        }
        else if (isMoving)
        {
            speed = Mathf.MoveTowards(
                speed,
                maxSpeed,
                acceleration * Time.deltaTime
            );
        }
        else
        {
            speed = Mathf.MoveTowards(
                speed,
                0f,
                deceleration * Time.deltaTime
            );
            if (particleScript != null) particleScript.StopShowingParticles();
        }

        body.Move(moveDirection * speed * Time.deltaTime);

        rightPrevPos = rightCurrentPos;
        leftPrevPos = leftCurrentPos;
    }

    public void ActivateSpeedBoost()
    {
        if (boostCoroutine != null)
        {
            StopCoroutine(boostCoroutine);
        }

        boostCoroutine = StartCoroutine(BoostRoutine());
    }

    private IEnumerator BoostRoutine()
    {
        isBoosting = true;
        yield return new WaitForSeconds(boostDuration);
        isBoosting = false;
        boostCoroutine = null;
    }

    private bool CalculateMoveHands()
    {
        float rightDist = Vector3.Distance(rightCurrentPos, rightPrevPos);
        float leftDist = Vector3.Distance(leftCurrentPos, leftPrevPos);

        bool rightMoving = rightDist > walkingDistance;
        bool leftMoving = leftDist > walkingDistance;

        if (!isBoosting)
        {
            if (rightDist > sprintDistance || leftDist > sprintDistance)
            {
                acceleration = sprintSpeed;
                if (particleScript != null) particleScript.FastSpeedParticles();
            }
            else if (rightDist > runningDistance || leftDist > runningDistance)
            {
                acceleration = runningSpeed;
                if (particleScript != null) particleScript.MidSpeedParticles();
            }
            else
            {
                acceleration = walkingSpeed;
                if (particleScript != null) particleScript.WalkSpeedParticles();
            }
        }

        return rightMoving || leftMoving;
    }
}