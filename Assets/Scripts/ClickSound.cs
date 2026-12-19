using UnityEngine;

public class ClickSound : MonoBehaviour
{
    [SerializeField] private AudioSource clickSound;
    [SerializeField] private AudioClip normalClip;
    [SerializeField] private AudioClip rareClip;

    // Καλείται από το OnClick του Button
    public void Play()
    {

        // ~10% πιθανότητα για τον σπάνιο ήχο
        if (Random.Range(0, 10) == 0)
            clickSound.clip = rareClip;
        else
            clickSound.clip = normalClip;

        // Λίγο διαφορετικός τόνος κάθε φορά
        clickSound.pitch = Random.Range(0.9f, 1.1f);
        clickSound.Play();
    }

}
