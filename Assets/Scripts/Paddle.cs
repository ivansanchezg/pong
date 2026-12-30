using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Paddle : MonoBehaviour {
    [SerializeField] private InputAction moveAction;
    [SerializeField] private float speed = 10f;
    [Header("CPU properties")]
    [SerializeField] private float cpuSpeed = 6f;
    [SerializeField] private Transform ball;

    public bool isCpu { get; set; }

    // maxY is 4 because the walls' inner edges are at ±4.8 and half the paddle's height is 0.8.
    private readonly float maxY = 4f;
    private Rigidbody2D body;
    private float input;
    private Vector2 startPosition;

    private void Awake() {
        body = GetComponent<Rigidbody2D>();
        startPosition = body.position;
    }

    private void OnEnable() {
        moveAction.Enable();
    }

    private void OnDisable() {
        moveAction.Disable();
    }

    private void Update() {
        input = moveAction.ReadValue<float>();
    }


    private void FixedUpdate() {
        float y;

        if (isCpu) {
            float maxStep = cpuSpeed * Time.fixedDeltaTime;
            y = Mathf.MoveTowards(body.position.y, ball.position.y, maxStep);
        } else {
            float deltaY = input * speed * Time.fixedDeltaTime;
            y = body.position.y + deltaY;
        }

        y = Mathf.Clamp(y, -maxY, maxY);
        body.MovePosition(new Vector2(body.position.x, y));
    }

    public void ResetPosition() {
        body.position = startPosition;
        transform.position = startPosition;
    }
}