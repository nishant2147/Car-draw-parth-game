using System.Collections.Generic;
using UnityEngine;

public class ParthManager : MonoBehaviour
{
    public List<DrawLine> drawLines;
    public GameObject playButton;
    private bool hasPlayedAnimation = false; // ? To prevent repeating

    private void Update()
    {
        bool allValid = true;

        foreach (DrawLine drawLine in drawLines)
        {
            if (!drawLine.IsPathValid())
            {
                allValid = false;
                break;
            }
        }

        // ? If all valid and animation not played yet ? play animation
        if (allValid && !hasPlayedAnimation)
        {
            playButton.SetActive(true);
            StartCoroutine(ScaleObject(playButton.transform, 1.2f, 15f));
            hasPlayedAnimation = true;
        }
        else if (!allValid)
        {
            playButton.SetActive(false);
            hasPlayedAnimation = false; // Reset so we can play again later
        }
    }

    public void OnPlayButtonClicked()
    {
        foreach (DrawLine drawLine in drawLines)
        {
            drawLine.StartCar();
        }

        playButton.SetActive(false);
        hasPlayedAnimation = false;
    }
    private System.Collections.IEnumerator ScaleObject(Transform target, float scaleAmount, float speed)
    {/*
        Vector3 originalScale = target.localScale;
        Vector3 targetScale = originalScale * scaleAmount;

        while (Vector3.Distance(target.localScale, targetScale) > 0.01f)
        {
            target.localScale = Vector3.Lerp(target.localScale, targetScale, Time.deltaTime * speed);
            yield return null;
        }

        while (Vector3.Distance(target.localScale, originalScale) > 0.01f)
        {
            target.localScale = Vector3.Lerp(target.localScale, originalScale, Time.deltaTime * speed);
            yield return null;
        }

        target.localScale = originalScale;*/

        Vector3 originalScale = target.localScale;
        Vector3 targetScale = originalScale * scaleAmount;

        while (true)
        {
            while (Vector3.Distance(target.localScale, targetScale) > 0.01f)
            {
                target.localScale = Vector3.Lerp(target.localScale, targetScale, Time.deltaTime * speed);
                yield return null;
            }

            while (Vector3.Distance(target.localScale, originalScale) > 0.01f)
            {
                target.localScale = Vector3.Lerp(target.localScale, originalScale, Time.deltaTime * speed);
                yield return null;
            }
        }
    }
}
