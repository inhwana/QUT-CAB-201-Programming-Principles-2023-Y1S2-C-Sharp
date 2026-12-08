
# Exercise T4Q1 – Word Analysis

## Overview

Create a C# program that analyses a given word and counts the number of **vowels** and **consonants** it contains.

The program should define a `Word` class with a static method called `TryCount`, which uses `out` parameters to return the number of vowels and consonants found in the input word.

---

## Requirements

### 1. Word Class

Create a class named `Word` with the following method:

```csharp
public static bool TryCount(string word, out int vowels, out int consonants)
```

The method must:

- Analyse the input word and count its vowels and consonants.
- Use case-insensitive comparison when identifying vowels.
- Return the counts through the `out` parameters.
- Return `true` if the analysis is successful.
- Return `false` if the input contains non-alphabetic characters.
- Set both `out` parameters to `-1` if the input is invalid.

### 2. Character Classification

For this exercise, use the following rules:

| Character Type | Definition |
|:---|:---|
| Vowels | `a`, `e`, `i`, `o`, `u` |
| Consonants | All other alphabetic characters |

Use the following C# method to determine whether a character is alphabetic:

```csharp
char.IsLetter(char)
```

### 3. User Interface

The program should provide a simple console interface that:

1. Displays the prompt `Enter a word:`.
2. Reads a word from the user.
3. Calls `Word.TryCount()` and stores the results in two variables.
4. Displays the appropriate message depending on whether the input is valid.

**Successful analysis:**

```text
There are {vowels} vowels and {consonants} consonants in the given word.
```

**Invalid input:**

```text
Invalid input. The word must not contain any non-alphabetic characters.
```

---

## Test Plan

The program will be evaluated using different input scenarios to ensure the method handles valid and invalid words correctly.

| Test Case | Input Scenario | Expected Behaviour |
|:---:|:---|:---|
| 1 | Lowercase word containing vowels and consonants | Correctly count both |
| 2 | Uppercase word containing vowels and consonants | Correctly count both |
| 3 | Mixed-case word | Correctly count both |
| 4 | Word containing only vowels | Consonant count should be `0` |
| 5 | Word containing only consonants | Vowel count should be `0` |
| 6 | Empty input | Return `true` with both counts as `0` |
| 7 | Word containing numbers or special characters | Return `false` with both counts as `-1` |

---

## Code Skeleton

### Program.cs

```csharp
namespace WordAnalysis;

class Program
{
    static void Main(string[] args)
    {
        // Keep the following line intact
        Console.WriteLine("===========================");

        int vowels, consonants;
        Console.WriteLine("Enter a word: ");

        // Call the TryCount method and store the results
        // in the vowels and consonants variables.

        // If TryCount returns true, display:
        // "There are {vowels} vowels and {consonants}
        // consonants in the given word."

        // If TryCount returns false, display:
        // "Invalid input. The word must not contain
        // any non-alphabetic characters."

        // Keep the following line intact
        Console.WriteLine("===========================");
    }
}
```

### Word.cs

```csharp
namespace WordAnalysis;

class Word
{
    /// <summary>
    /// Analyses the given word and returns the counts of
    /// vowels and consonants. A valid word contains only
    /// alphabetic characters.
    /// </summary>
    /// <param name="word">The word to analyze.</param>
    /// <param name="vowels">The number of vowels in the word.</param>
    /// <param name="consonants">The number of consonants in the word.</param>
    /// <returns>
    /// True if the word is valid and the analysis is successful,
    /// false otherwise.
    /// </returns>

    // Implement the TryCount method here.
}
```

---

## Key Concepts Practised

- Classes and static methods
- Method parameters and `out` parameters
- Boolean return values
- String and character manipulation
- Conditional statements (`if` / `else`)
- Loops and iteration
- Character validation using `char.IsLetter()`
- Case-insensitive character comparison

---

## Expected Learning Outcome

By completing this exercise, you should be able to create a reusable method that validates a string, processes individual characters, and returns multiple results using `out` parameters.
