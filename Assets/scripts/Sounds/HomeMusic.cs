using UnityEngine;

public class HomeMusic : MonoBehaviour
{
    private AudioSource bgMusichome;

    void Start()
    {
        // Get or Add AudioSource
        bgMusichome = GetComponent<AudioSource>();

        if (bgMusichome == null)
        {
            Debug.LogError("No AudioSource found on " + gameObject.name);
            return; // Exit if there's no AudioSource
        }

        // Ensure an AudioClip is assigned before playing
        if (bgMusichome.clip == null)
        {
            Debug.LogError("No AudioClip assigned to AudioSource on " + gameObject.name);
            return;
        }

        // Start Background Music
        bgMusichome.loop = true;
        bgMusichome.volume = 0.2f;
        bgMusichome.Play();
    }
}
