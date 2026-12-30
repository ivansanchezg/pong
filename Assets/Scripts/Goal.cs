using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private bool isLeftGoal;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Ball ball))
        {
            return;
        }

        gameManager.ScorePoint(isLeftGoal);
    }
}