using UnityEngine;
using TMPro; // Χρειάζεται για να δουλέψουμε με TextMeshPro

public class UIManager : MonoBehaviour
{
    // Το Text που δείχνει το score
    [SerializeField] private TextMeshProUGUI scoreText;

    // Δείχνει το score στην οθόνη
    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score;
    }
}
