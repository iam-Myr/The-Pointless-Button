using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Πόσες φορές έχει πατηθεί το κουμπί
    int score = 0;

    // Καλείται από το OnClick του Button
    // (πρέπει να είναι public, αλλιώς δεν φαίνεται στον Inspector!)
    public void AddScore()
    {
        score++;
        Debug.Log("Score: " + score);
    }
}
