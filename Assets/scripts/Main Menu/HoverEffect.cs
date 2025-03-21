using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class DotHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject exploreText;
    private AudioSource hoverSound;  // Same as Walk script
    private Vector3 originalScale;
    private Color originalColor;
    private RawImage dotImage;

    void Start()
    {
        // Get UI Elements
        if (exploreText != null)
            exploreText.SetActive(false);

        dotImage = GetComponent<RawImage>();
        if (dotImage != null)
        {
            originalColor = dotImage.color;
        }

        originalScale = transform.localScale;

        // Get AudioSource
        hoverSound = GetComponent<AudioSource>();

        if (hoverSound == null)
        {
            Debug.LogError("No AudioSource found for hover sound on " + gameObject.name);
            return;
        }

        // Ensure hover sound does not loop
        hoverSound.loop = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (exploreText != null)
            exploreText.SetActive(true);

        if (dotImage != null)
        {
            dotImage.color = Color.red;
        }

        // Play sound like Walk script
        if (!hoverSound.isPlaying)
        {
            hoverSound.Play();
        }

        StopAllCoroutines();
        StartCoroutine(ScaleOverTime(originalScale * 1.2f, 0.2f));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (exploreText != null)
            exploreText.SetActive(false);

        if (dotImage != null)
        {
            dotImage.color = originalColor;
        }

        StopAllCoroutines();
        StartCoroutine(ScaleOverTime(originalScale, 0.2f));
    }

    private IEnumerator ScaleOverTime(Vector3 targetScale, float duration)
    {
        float time = 0;
        Vector3 startScale = transform.localScale;

        while (time < duration)
        {
            transform.localScale = Vector3.Lerp(startScale, targetScale, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
        transform.localScale = targetScale;
    }
}
