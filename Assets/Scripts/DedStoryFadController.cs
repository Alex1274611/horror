using System.Collections;
using UnityEngine;

public class DedStoryFadController : MonoBehaviour
{
    public float fadDuration = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        float initialAlpha = canvasGroup.alpha;
        float elapsedTime = 0f;

        while (elapsedTime < fadDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(initialAlpha, 0f, elapsedTime / fadDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
