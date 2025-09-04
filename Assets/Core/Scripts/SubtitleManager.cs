using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;

public class SubtitleManager : MonoBehaviour
{
    // Static instance of the SubtitleManager which allows it to be accessed by any other script.
    public static SubtitleManager Instance { get; private set; }

    [Header("Setup")]
    [Tooltip("The parent object for the generated subtitle lines.")]
    public GameObject subtitleTextContainer;

    [Tooltip("The TextMeshProUGUI object to use as a template for each line.")]
    public TextMeshProUGUI textPrefab;

    [Header("Wrapping Settings")]
    [Tooltip("The maximum width in pixels a line can have before wrapping.")]
    public float maxWidth = 800f;

    [Tooltip("The vertical distance between each new line of text.")]
    public float lineHeight = 50f;

    private Coroutine currentSubtitleCoroutine;

    private void Awake()
    {
        // Singleton pattern implementation.
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public void ShowSubtitle(string text, float duration = -1f)
    {
        StopSubtitle();

        string fixedText = StringUtils.ReplaceBoldTagsPerWord(text);
        fixedText = StringUtils.ReplaceCustomTagsPerWord(text);
        fixedText = StringUtils.InverseLines(fixedText);

        fixedText = ArabicSupport.ArabicFixer.Fix(fixedText, true, false);
        fixedText = new string(fixedText.Reverse().ToArray());

        GenerateWrappedSubtitles(fixedText);

        if (duration > 0f)
        {
            currentSubtitleCoroutine = StartCoroutine(HideSubtitleAfterDelay(duration));
        }
    }

    /// <summary>
    /// Generates subtitle objects, handling both explicit newlines and automatic width-based wrapping.
    /// </summary>
    /// <param name="text">The subtitle text to display.</param>
    private void GenerateWrappedSubtitles(string text)
    {
        // Split the text by newline characters to handle manually inserted line breaks.
        string[] lines = text.Split('\n');
        float currentY = 0f;

        // Process each line individually to apply word wrapping.
        foreach (string line in lines)
        {
            string[] words = line.Split(' ');
            if (words.Length == 0) continue;

            string currentLineText = "";

            foreach (string word in words)
            {
                // Skip empty entries that can result from multiple spaces.
                if (string.IsNullOrEmpty(word)) continue;

                if (string.IsNullOrEmpty(currentLineText))
                {
                    currentLineText = word;
                    continue;
                }

                string testLine = currentLineText + " " + word;
                Vector2 preferredValues = textPrefab.GetPreferredValues(testLine);

                // If the new word exceeds the max width, create a TMP object for the current line.
                if (preferredValues.x > maxWidth)
                {
                    CreateTmpObject(currentLineText, currentY);
                    currentLineText = word;
                    currentY -= lineHeight; // Move down for the wrapped line.
                }
                else
                {
                    // Otherwise, add the word to the current line.
                    currentLineText = testLine;
                }
            }

            // Create a TMP object for the last remaining part of the line.
            if (!string.IsNullOrEmpty(currentLineText))
            {
                CreateTmpObject(currentLineText, currentY);
            }

            // After processing a line and all its wrapped parts, move the Y position down for the next explicit line.
            currentY -= lineHeight;
        }
    }


    private void CreateTmpObject(string text, float yPosition)
    {
        TextMeshProUGUI newTextObject = Instantiate(textPrefab, subtitleTextContainer.transform);
        newTextObject.rectTransform.anchoredPosition = new Vector2(0, yPosition);
        newTextObject.text = text;
        newTextObject.gameObject.SetActive(true);
    }

    private IEnumerator HideSubtitleAfterDelay(float duration)
    {
        yield return new WaitForSeconds(duration);
        ClearSubtitles();
    }

    private void ClearSubtitles()
    {
        foreach (Transform child in subtitleTextContainer.transform)
        {
            Destroy(child.gameObject);
        }
    }

    public void StopSubtitle()
    {
        if (currentSubtitleCoroutine != null)
        {
            StopCoroutine(currentSubtitleCoroutine);
            currentSubtitleCoroutine = null;
        }
        ClearSubtitles();
    }
}