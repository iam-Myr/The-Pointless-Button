using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Το UIManager (το συνδέουμε από τον Inspector)
    [SerializeField] private UIManager uiManager;

    int score = 0;

    void Start()
    {
        // Δείχνουμε από την αρχή "Score: 0"
        uiManager.UpdateScore(score);
    }

    // Καλείται από το OnClick του Button
    public void AddScore()
    {
        score++;
        uiManager.UpdateScore(score);
    }
}
