
# Exercise T4Q2 – Directional Inputs

## Overview

Create a C# program that processes a sequence of directional inputs and calculates the **Manhattan distance** from the origin based on those inputs.

The program should define a `Direction` class with a static method called `TryParse`, which takes a single character (`N`, `S`, `E`, `W` or their lowercase variants) and returns the change in position through `out` parameters.

### What is Manhattan Distance?

Manhattan distance is the sum of the absolute values of the horizontal and vertical distances travelled from the origin.

For example, if the user enters three units north and four units east (`NNNEEEE`), the Manhattan distance is:

```text
3 + 4 = 7
```

---

## Requirements

### 1. Direction Class

Create a class named `Direction` with the following method:

```csharp
public static bool TryParse(char ch, out int xDiff, out int yDiff)
```

The method must:

- Analyse the input character and determine the corresponding direction.
- Support both uppercase and lowercase directional characters.
- Return the change in position through the `out` parameters.
- Return `true` if the input is a valid directional character.
- Return `false` if the input is not a valid direction.
- Set both `out` parameters to `0` if the input is invalid.

### 2. Directional Mapping

The `xDiff` value represents the change in the horizontal (x) direction, while `yDiff` represents the change in the vertical (y) direction.

Use the following directional mapping:

| Direction | xDiff | yDiff |
|:---:|:---:|:---:|
| N | 0 | -1 |
| S | 0 | 1 |
| E | 1 | 0 |
| W | -1 | 0 |

**Note:** North decreases the y-coordinate, while south increases it.

### 3. User Interface and Algorithm

The program should provide a simple console interface that:

1. Initialises the current position variables `x` and `y` to `0`.
2. Prompts the user with `Enter a path consisting of N, S, E, W:`.
3. Reads the directional path from the user.
4. Iterates through each character in the path.
5. Calls `Direction.TryParse()` for each character, using `out` parameters to retrieve `xDiff` and `yDiff`.
6. If `TryParse()` returns `true`:
   - Updates the horizontal position by adding `xDiff` to `x`.
   - Updates the vertical position by adding `yDiff` to `y`.
7. If `TryParse()` returns `false`, displays:

```text
Could not parse a character.
```

8. After processing the entire path, calculates the Manhattan distance using the final coordinates.

The Manhattan distance is calculated using:

```csharp
distance = Math.Abs(x) + Math.Abs(y);
```

The program should display the final result using:

```text
The Manhattan distance from the origin is {distance}.
```

---

## Test Plan

The program will be evaluated using different input scenarios to ensure that valid and invalid directional inputs are handled correctly.

| Test Case | Input Scenario | Expected Behaviour |
|:---:|:---|:---|
| 1 | Path containing all four directions (`NSEW`) | Correctly calculate the final distance |
| 2 | Mixed-case directional inputs (`nSEw`) | Correctly process uppercase and lowercase characters |
| 3 | Repeated directions (`NNNN`) | Correctly accumulate movement |
| 4 | Path containing invalid characters (`NSXW`) | Display an error for each invalid character |
| 5 | Empty input | Return a Manhattan distance of `0` |
| 6 | Valid directions mixed with non-alphabetic characters (`N,SE1W`) | Process valid directions and report invalid characters |

---

## Example Program Runs

### Example 1 – Mixed Case with Valid Directions

**Input:**

```text
===========================
Enter a path consisting of N, S, E, W: NnNnEeEsW
```

**Output:**

```text
The Manhattan distance from the origin is 5.
===========================
```

**Explanation:**

The final position is `(2, -3)`.

Using the Manhattan distance formula:

```text
|2| + |-3| = 2 + 3 = 5
```

The following table shows how each character affects the position:

| Character | xDiff | yDiff | x | y |
|:---:|---:|---:|---:|---:|
| N | 0 | -1 | 0 | -1 |
| n | 0 | -1 | 0 | -2 |
| N | 0 | -1 | 0 | -3 |
| n | 0 | -1 | 0 | -4 |
| E | 1 | 0 | 1 | -4 |
| e | 1 | 0 | 2 | -4 |
| E | 1 | 0 | 3 | -4 |
| s | 0 | 1 | 3 | -3 |
| W | -1 | 0 | 2 | -3 |

### Example 2 – Invalid Input

**Input:**

```text
===========================
Enter a path consisting of N, S, E, W: N@SEW1
```

**Output:**

```text
Could not parse a character.
Could not parse a character.
The Manhattan distance from the origin is 0.
===========================
```

**Explanation:**

The final position is `(0, 0)`, resulting in a Manhattan distance of `0`.

Invalid characters are reported but do not affect the current position.

| Character | xDiff | yDiff | x | y | Status |
|:---:|---:|---:|---:|---:|:---|
| N | 0 | -1 | 0 | -1 | Valid |
| @ | 0 | 0 | 0 | -1 | Invalid |
| S | 0 | 1 | 0 | 0 | Valid |
| E | 1 | 0 | 1 | 0 | Valid |
| W | -1 | 0 | 0 | 0 | Valid |
| 1 | 0 | 0 | 0 | 0 | Invalid |

---

## Code Skeleton

### Program.cs

```csharp
namespace DirectionalInputs;

class Program
{
    static void Main(string[] args)
    {
        // Keep the following lines intact
        Console.WriteLine("===========================");

        int x = 0, y = 0;
        int distance;
        Console.WriteLine("Enter a path consisting of N, S, E, W: ");

        // Insert your solution here
        // Loop through each character in the path

            // Call the TryParse method for the current character,
            // providing the character and using out parameters
            // to get the change in position (xDiff, yDiff).

            // If TryParse returns true, update the current
            // position (x and y) by adding xDiff to x
            // and yDiff to y.

            // If TryParse returns false, display:
            // "Could not parse a character."

        // Calculate the Manhattan distance from the origin
        // and store it in the variable called distance.

        // Keep the following lines intact
        Console.WriteLine(
            $"The Manhattan distance from the origin is {distance}."
        );

        Console.WriteLine("===========================");
    }
}
```

### Direction.cs

```csharp
namespace DirectionalInputs;

class Direction
{
    /// <summary>
    /// Parses the specified character and outputs the change
    /// in position.
    /// </summary>
    /// <param name="ch">The character to parse.</param>
    /// <param name="xDiff">The change in the horizontal (x) direction.</param>
    /// <param name="yDiff">The change in the vertical (y) direction.</param>
    /// <returns>True if the character is valid; otherwise, false.</returns>

    // Implement the TryParse method here.
}
```

---

## Key Concepts Practised

- Classes and static methods
- Method parameters and `out` parameters
- Boolean return values
- Character parsing and comparison
- Handling uppercase and lowercase characters
- Loops and iteration
- Conditional statements (`if` / `else`)
- Coordinate systems and position tracking
- Mathematical operations using `Math.Abs()`
- Manhattan distance calculations

---

## Expected Learning Outcome

By completing this exercise, you should be able to create a reusable method that parses directional characters, validates input, updates coordinates and calculates Manhattan distance using mathematical operations and `out` parameters.
