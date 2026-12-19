using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void Play()
    {
        Debug.Log("Pressed Play!");
        // Φορτώνει τη Scene με αυτό το όνομα
        SceneManager.LoadScene("2_Game");
    }

    public void Quit()
    {
        
        Debug.Log("Pressed Quit!");
        // Κλείναι μόνο σε build
        Application.Quit();
    }
}