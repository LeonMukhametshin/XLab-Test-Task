using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RainCloudController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rainHeight = 5f;
    [SerializeField] private float arrivalThreshold = 0.1f;
    [SerializeField] private ParticleSystem rainParticles;

    [Header("Characters")]
    [SerializeField] private List<Transform> characterTargets = new List<Transform>();

    private bool isMoving = false;
    private Coroutine movementCoroutine;
    private CloudState currentState;
    public Transform CurrentTarget { get; private set; }

    private void Start()
    {
        StopRain();
        if (characterTargets.Count > 0)
        {
            CurrentTarget = characterTargets[0];
            SwitchToRaining(CurrentTarget);
        }
    }

    private void Update()
    {
        currentState?.Update();

        if (Input.GetKeyDown(KeyCode.Z))
        {
            MoveToNextCharacter();
        }
    }

    public void MoveToNextCharacter()
    {
        if (isMoving || characterTargets.Count == 0) return;

        int nextIndex = (characterTargets.IndexOf(CurrentTarget) + 1) % characterTargets.Count;
        StartMovement(characterTargets[nextIndex]);
    }

    private void StartMovement(Transform newTarget)
    {
        if (movementCoroutine != null)
        {
            StopCoroutine(movementCoroutine);
        }
        movementCoroutine = StartCoroutine(MoveToTargetCoroutine(newTarget));
    }

    private IEnumerator MoveToTargetCoroutine(Transform target)
    {
        CurrentTarget = target;
        isMoving = true;
        SwitchToMoving(target);

        Vector3 startPos = transform.position;
        Vector3 endPos = GetTargetPosition(target);
        float journeyLength = Vector3.Distance(startPos, endPos);
        float startTime = Time.time;

        while (Vector3.Distance(transform.position, endPos) > arrivalThreshold)
        {
            float distanceCovered = (Time.time - startTime) * moveSpeed;
            float fraction = distanceCovered / journeyLength;
            transform.position = Vector3.Lerp(startPos, endPos, fraction);
            yield return null;
        }

        transform.position = endPos;
        isMoving = false;
        SwitchToRaining(target);
    }

    public void SwitchToRaining(Transform target)
    {
        ChangeState(new RainingState(this, target));
    }

    public void SwitchToMoving(Transform target)
    {
        ChangeState(new MovingState(this, target));
    }

    private void ChangeState(CloudState newState)
    {
        if (currentState?.GetType() == newState.GetType()) return;

        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }

    public Vector3 GetTargetPosition(Transform target)
    {
        return target.position + Vector3.up * rainHeight;
    }

    public void StartRain()
    {
        rainParticles.Play();
    }

    public void StopRain()
    {
        rainParticles.Stop();
    }
}