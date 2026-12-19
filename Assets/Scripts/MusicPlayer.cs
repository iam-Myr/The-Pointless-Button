using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    void Awake()
    {
        // Δεν καταστρέφεται όταν αλλάζει η Scene
        DontDestroyOnLoad(gameObject);
    }
}
