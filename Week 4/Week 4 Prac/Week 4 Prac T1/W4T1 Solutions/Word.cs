namespace WordAnalysis;
class Word
{
    private static char[] VOWELS = { 'a', 'e', 'i', 'o', 'u' };

    /// <summary>
    /// Analyses the given word and returns the counts of vowels and consonants. A valid word contains only alphabetic characters.
    /// </summary>
    /// <param name="word">The word to analyze.</param>
    /// <param name="vowels">The number of vowels in the word.</param>
    /// <param name="consonants">The number of consonants in the word.</param>
    /// <returns>True if the word is valid and the analysis is successful, false otherwise.</returns>
    public static bool TryCount(string word, out int vowels, out int consonants)
    {
        vowels = 0;
        consonants = 0;
        foreach (char ch in word)
        {
            if (!char.IsLetter(ch)) return false;
            if (IsVowel(ch)) vowels++;
            else consonants++;
        }
        return true;
    }

    private static bool IsVowel(char c)
    {
        foreach (char vowel in VOWELS)
        {
            if (c == vowel) return true;
        }
        return false;
    }
}