using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour {
    [Header("Ball settings")]
    [SerializeField] private float startSpeed = 8f;
    [SerializeField] private float speedIncrease = 0.5f;
    [SerializeField] private float maxSpeed = 16f;
    [SerializeField] private float maxBounceAngle = 60f;

    [Header("Audio")]
    [SerializeField] private AudioClip paddleSound;
    [SerializeField] private AudioClip wallSound;

    private Rigidbody2D body;
    private float speed;

    private AudioSource audioSource;

    private void Awake() {
        body = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    public void ServeTowards(float directionX) {
        StartCoroutine(ServeAfterDelay(1f, directionX));
    }

    public void ResetBall() {
        StopAllCoroutines();
        body.linearVelocity = Vector2.zero;
        body.position = Vector2.zero;
        transform.position = Vector3.zero;
    }

    private IEnumerator ServeAfterDelay(float delay, float directionX) {
        yield return new WaitForSeconds(delay);
        speed = startSpeed;
        Launch(directionX, Random.Range(-30f, 30f));
    }

    private void Launch(float directionX, float angle) {
        float radians = angle * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(directionX * Mathf.Cos(radians), Mathf.Sin(radians));
        body.linearVelocity = direction * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (!collision.collider.TryGetComponent(out Paddle paddle)) {
            audioSource.PlayOneShot(wallSound);
            return;
        }

        audioSource.PlayOneShot(paddleSound);

        float offset = body.position.y - paddle.transform.position.y;
        float normalizedOffset = Mathf.Clamp(offset / collision.collider.bounds.extents.y, -1f, 1f);
        float directionX = Mathf.Sign(body.position.x - paddle.transform.position.x);

        speed = Mathf.Min(speed + speedIncrease, maxSpeed);

        float angle = normalizedOffset * maxBounceAngle;
        float minAngle = 10f;
        if (Mathf.Abs(angle) < minAngle) {
            angle = angle >= 0f ? minAngle : -minAngle;
        }

        Launch(directionX, angle);
    }
}