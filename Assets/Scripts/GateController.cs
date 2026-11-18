
using UnityEngine;

public class GateController : MonoBehaviour
{
    [Header("Gate Settings")]
    public float openHeight = 2.5f;
    public float openSpeed = 3f;

    private Vector3 closedPosition;
    private Vector3 targetPosition;

    private void Awake()
    {
        closedPosition = transform.position;
        targetPosition = closedPosition;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            openSpeed * Time.deltaTime
        );
    }

    public void OpenGate()
    {
        targetPosition = closedPosition +
                         Vector3.up * openHeight;
    }

    public void CloseGate()
    {
        targetPosition = closedPosition;
    }
}
