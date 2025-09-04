using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine; // For StringSplitOptions if not available in your .NET version

/// <summary>
/// A utility class for string manipulations.
/// </summary>
public static class StringUtils
{
    /// <summary>
    /// Replaces text between &lt;t&gt; and &lt;/t&gt; by wrapping each word individually
    /// between &lt;00ffffff#&gt; and &lt;ffffffff#&gt; tags.
    /// </summary>
    public static string ReplaceCustomTagsPerWord(string inputText)
    {
        if (string.IsNullOrEmpty(inputText))
        {
            return inputText;
        }

        // The regular expression pattern to find text between <t> and </t>.
        const string pattern = @"<t>(.*?)</t>";

        // Use a MatchEvaluator to define a custom replacement for each match found.
        return Regex.Replace(inputText, pattern, match =>
        {
            // Get the content captured between the <t> tags (e.g., "New T").
            string innerText = match.Groups[1].Value;

            // Split the content into individual words.
            // This handles multiple spaces between words gracefully.
            string[] words = innerText.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);

            // If there are no words, return an empty string.
            if (words.Length == 0)
            {
                return string.Empty;
            }

            // Wrap each word with the new tags and join them back with spaces.
            // Using LINQ's Select to transform each word.
            return string.Join(" ", words.Select(word => $"<00ffffff#>{word}<ffffffff#>"));
        });
    }

    /// <summary>
    /// Replaces text between &lt;b&gt; and &lt;/b&gt; by wrapping each word individually
    /// with its own &lt;b&gt; and &lt;/b&gt; tags.
    /// </summary>
    /// <param name="inputText">The input string to process.</param>
    /// <returns>The modified string.</returns>
    public static string ReplaceBoldTagsPerWord(string inputText)
    {
        if (string.IsNullOrEmpty(inputText))
        {
            return inputText;
        }

        const string pattern = @"<b>(.*?)<b/>";

        return Regex.Replace(inputText, pattern, match =>
        {
            // Get the content captured between the <b> tags (e.g., "New T").
            string innerText = match.Groups[1].Value;

            // Split the content into individual words.
            string[] words = innerText.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);

            if (words.Length == 0)
            {
                return string.Empty;
            }

            // Wrap each word with <b> tags and join them back with spaces.
            return string.Join(" ", words.Select(word => $"<b>{word}</b>"));
        });
    }

    /// <summary>
    /// Reverses the order of lines in a given string.
    /// </summary>
    /// <param name="inputText">The string containing lines to be reversed.</param>
    /// <returns>A new string with the lines in reversed order.</returns>
    public static string InverseLines(string inputText)
    {
        if (string.IsNullOrEmpty(inputText))
        {
            return inputText;
        }

        // Split the string into lines, removing any empty entries.
        string[] lines = inputText.Split(
            new[] { "\r\n", "\r", "\n" },
            StringSplitOptions.None
        );

        // Reverse the array of lines. [1, 2, 6]
        Array.Reverse(lines);

        // Join the lines back together with the appropriate newline character.
        return string.Join(Environment.NewLine, lines);
    }
}