using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
    [SerializeField] private float startSpeed = 8f;
    [SerializeField] private float speedIncrease = 0.5f;
    [SerializeField] private float maxSpeed = 16f;
    [SerializeField] private float maxBounceAngle = 60f;

    private Rigidbody2D body;
    private float speed;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        StartCoroutine(ServeAfterDelay(1f));
    }

    private IEnumerator ServeAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Serve();
    }

    private void Serve()
    {
        speed = startSpeed;
        float directionX = Random.value < 0.5f ? -1f : 1f;
        Launch(directionX, Random.Range(-30f, 30f));
    }

    private void Launch(float directionX, float angle)
    {
        float radians = angle * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(directionX * Mathf.Cos(radians), Mathf.Sin(radians));
        body.linearVelocity = direction * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.TryGetComponent(out Paddle paddle))
        {
            return;
        }

        float offset = body.position.y - paddle.transform.position.y;
        float normalizedOffset = Mathf.Clamp(offset / collision.collider.bounds.extents.y, -1f, 1f);
        float directionX = Mathf.Sign(body.position.x - paddle.transform.position.x);

        speed = Mathf.Min(speed + speedIncrease, maxSpeed);
        Launch(directionX, normalizedOffset * maxBounceAngle);
    }
}