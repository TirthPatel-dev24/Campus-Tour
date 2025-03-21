using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    private AudioSource bgMusic;

    void Start()
    {
        // Get Background Music Audio Source
        bgMusic = GetComponent<AudioSource>();

        if (bgMusic == null)
        {
            Debug.LogError("No AudioSource found for background music on " + gameObject.name);
            return;
        }

        // Start Background Music
        bgMusic.loop = true;
        bgMusic.volume = 0.2f;
        bgMusic.Play();
    }
}
