using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Paddle : MonoBehaviour
{
    [SerializeField] private InputAction moveAction;
    [SerializeField] private float speed = 10f;
    // maxY is 4 because the walls' inner edges are at ±4.8 and half the paddle's height is 0.8.
    [SerializeField] private float maxY = 4f;

    private Rigidbody2D body;
    private float input;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Update()
    {
        input = moveAction.ReadValue<float>();
    }

    private void FixedUpdate()
    {
        float deltaY = input * speed * Time.fixedDeltaTime;
        float y = body.position.y + deltaY;
        y = Mathf.Clamp(y, -maxY, maxY);
        body.MovePosition(new Vector2(body.position.x, y));
    }
}