# Exercise T4Q7 – DrawShapes

## Overview

This is intended to be a **mini capstone exercise**, requiring multiple concepts you have learned so far, specifically:

- Interfaces
- Classes
- Methods (both static and instance)
- Using methods with `out` parameters
- Counter-controlled loops

Even if there is not enough time to complete this exercise in class, you should still attempt it in your own time. You may even find it helpful to come back to this exercise in later weeks to practise your skills.

---

## Task Description

Create a C# program that allows users to draw simple shapes on a 2D canvas.

You will define an `IDrawable` interface with a `Draw` method, and implement two classes that implement this interface:

- `Square` – draws a square from the **top-left corner**.
- `Circle` – draws a circle from the **centre**.

---

## Requirements

### 1. IDrawable Interface

Define an interface named `IDrawable` with the following method:

- `Draw(Canvas canvas)` – Draws the shape on the canvas. The size and position of the shape are determined by the class that implements this interface.

#### Canvas Coordinate System

The coordinates start from the **top-left corner** of the canvas, with the x-axis increasing to the right and the y-axis increasing downwards.

For example, the following canvas has a size of 5x5. The top-left corner is at point `(x, y) = (0, 0)`, while the bottom-right corner is at point `(x, y) = (4, 4)`.

| y \ x | 0 | 1 | 2 | 3 | 4 |
|:---:|:---:|:---:|:---:|:---:|:---:|
| **0** | `.` | `.` | `.` | `.` | `.` |
| **1** | `.` | `.` | `.` | `.` | `.` |
| **2** | `.` | `.` | `.` | `.` | `.` |
| **3** | `.` | `.` | `.` | `.` | `.` |
| **4** | `.` | `.` | `.` | `.` | `.` |

### 2. Square Class

Create a class named `Square` that implements `IDrawable`, with the following members:

- **Private field** `sideLength` (`int`).
- **Constructor** `Square(int x, int y, int sideLength)` – Initialises the position and side length of the square.
- **Method** `Draw(Canvas canvas)` (from `IDrawable`) – Draws the square on the canvas, starting from the specified top-left corner.

Drawing rules:

- Ignore any points outside the canvas (negative index, or index >= canvas size). There is no need to display an error message.
- This can be done by checking the `x` and `y` values before drawing the point, and skipping the drawing using `continue;` if the values are invalid.
- You can call `canvas.PlotPoint(x, y);` to plot a point `(x, y)` on the canvas.

For example, a square with side length 3 drawn from the top-left corner `(x, y) = (0, 0)` looks like this:

```text
###
###
###
```

### 3. Circle Class

Create a class named `Circle` that implements `IDrawable`, with the following members:

- **Private field** `radius` (`int`).
- **Constructor** `Circle(int x, int y, int radius)` – Initialises the position of the centre and the radius of the circle. The radius is the number of points from the centre to the middle point of any side.
- **Method** `Draw(Canvas canvas)` (from `IDrawable`) – Draws the circle on the canvas, with the centre of the circle aligned with the specified location.

Drawing rules:

- Ignore any points outside the canvas (negative index, or index >= canvas size) in a similar manner to the `Square`.
- Use the following formula to determine whether a point `(x, y)` is inside the circle. Note that to make the circle look nicer, we use `radius - 0.5` instead of the radius.

```text
(x - centerX)^2 + (y - centerY)^2 <= (radius - 0.5)^2
```

For example, a circle with radius 4 and its centre at point `(x, y) = (3, 3)` looks like this:

```text
..###..
.#####.
#######
#######
#######
.#####.
..###..
```

### 4. Program Class

The `Main` method is used to read the input from the user, create the canvas, and draw the shapes. It will need to call other methods from the `Program` class, as well as methods from the `Square`, `Circle` and `Canvas` classes.

The `Program` class contains the following methods:

| Method | Responsibility |
|:---|:---|
| `ReadSquareProperties(Canvas canvas, out int x, out int y, out int size)` | Reads the position and size of the square from the user. Uses `Utils.ReadPosition` and `Utils.ReadNonNegativeInteger` to read the position and size, respectively. |
| `ReadCircleProperties(Canvas canvas, out int x, out int y, out int radius)` | Reads the position and radius of the circle from the user. Uses `Utils.ReadPosition` and `Utils.ReadNonNegativeInteger` to read the position and radius, respectively. |
| `ReadCanvasSize()` | Reads the canvas size from the user (already implemented in the skeleton). |

---

## Main Program

The following high-level algorithm is provided to give you an idea of the input and output of the program. However, you should follow the **XML-style comments** in the code for implementation details.

### 1. Read the Canvas Size

Read the canvas size (a single integer) from the user using the prompt:

```text
Enter the canvas size:
```

The canvas size must be a **positive integer**. If the user enters an invalid value, display the following error message and repeat the prompt:

```text
Invalid input. The canvas size must be a positive integer.
```

### 2. Read the Square Properties

Read the position `(x, y)` of the square using the prompt:

```text
Enter the position of the square in the form x, y:
```

The position must be a valid point on the canvas. If the user enters an invalid value, display the following error message and repeat the prompt:

```text
Invalid input. The position must be a valid (x,y) point on the canvas.
```

Read the side length of the square using the prompt:

```text
Enter the side length of the square:
```

The side length must be a **non-negative integer**. If the user enters an invalid value, display the following error message and repeat the prompt:

```text
Invalid input. The side length must be a non-negative integer.
```

### 3. Read the Circle Properties

Read the position `(x, y)` of the circle using the prompt:

```text
Enter the position of the circle in the form x, y:
```

Similar to the square, the position must be a valid point on the canvas.

Read the radius of the circle using the prompt:

```text
Enter the radius of the circle:
```

The radius must be a **non-negative integer**. If the user enters an invalid value, display the following error message and repeat the prompt:

```text
Invalid input. The radius must be a non-negative integer.
```

### 4. Create the Objects

1. Create an instance of the `Canvas` class with the specified size.
2. Create an instance of the `Square` class with the specified side length and location.
3. Create an instance of the `Circle` class with the specified radius and location.

### 5. Draw and Display

1. Call the `Draw` method on the `Square` object, passing the canvas as an argument.
2. Call the `Draw` method on the `Circle` object, passing the canvas as an argument.
3. Call the `Display` method on the `Canvas` object to display the canvas on the console.

---

## Test Plan

The program will be evaluated by running it multiple times, providing different inputs to test various scenarios. The observed output from the program will be compared to the expected output. The test cases cover various aspects of the program, split into four stages.

### Stage 1: Input Validation and Canvas Creation

By completing the two static methods in `Program.cs`, implementing `Main` up to step 4, and creating the `IDrawable` interface, you will be able to pass the following tests, even without implementing the `Square` and `Circle` classes.

- Valid canvas size, square properties, and circle properties
- Invalid canvas size (negative integer, non-integer, etc.)
- Invalid square properties (negative integer, non-integer, etc.)
- Invalid circle properties (negative integer, non-integer, etc.)

### Stage 2: Drawing Only a Square

By completing the `Square` class, you will be able to pass the following tests, even without implementing the `Circle` class. These tests assume that all inputs are valid.

- Small square, top-left corner
- Small square, random location in canvas
- Medium square, top-left corner
- Medium square, random location in canvas
- Large square, top-left corner
- Out of bounds square, top-left corner
- Out of bounds square, random location in canvas

### Stage 3: Drawing Only a Circle

By completing the `Circle` class, you will be able to pass the following tests. These tests assume that all inputs are valid.

- Small circle, middle of canvas
- Small circle, random location in canvas
- Medium circle, middle of canvas
- Medium circle, random location in canvas
- Large circle, middle of canvas
- Out of bounds circle, middle of canvas
- Out of bounds circle, random location in canvas

### Stage 4: Drawing a Square and a Circle

By completing all tasks, you will be able to pass the following tests. These tests assume that all inputs are valid.

- No overlap between square and circle
- Overlapped square and circle

---

## Example Program Run

```text
===========================
Enter the canvas size:
-1
Invalid input. The canvas size must be a positive integer.
Enter the canvas size:
0
Invalid input. The canvas size must be a positive integer.
Enter the canvas size:
35
Enter the position of the square in the form x,y:
5
Invalid input. The position must be a valid (x,y) point on the canvas.
Enter the position in the form x, y:
-1,-1
Invalid input. The position must be a valid (x,y) point on the canvas.
Enter the position in the form x, y:
40,40
Invalid input. The position must be a valid (x,y) point on the canvas.
Enter the position in the form x, y:
20,30
Enter the side length of the square:
26
Enter the position of the circle in the form x,y:
0,0,0
Invalid input. The position must be a valid (x,y) point on the canvas.
Enter the position in the form x, y:
10,15
Enter the radius of the circle:
12
The canvas looks like this:
-----------------------------------
...................................
...................................
...................................
...................................
.......#######.....................
.....###########...................
...###############.................
..#################................
.###################...............
.###################...............
#####################..............
#####################..............
######################.............
######################.............
######################.............
######################.............
######################.............
######################.............
######################.............
#####################..............
#####################..............
.###################...............
.###################...............
..#################................
...###############.................
.....###########...................
.......#######.....................
...................................
...................................
...................................
....................###############
....................###############
....................###############
....................###############
....................###############
-----------------------------------
===========================
```

### Sample Inputs for Testing

You can copy the following inputs and paste them into the console to save time during testing.

```text
-1
0
35
5
-1,-1
40,40
20,30
26
0,0,0
10,15
12
```

---

## Code Skeleton

### Program.cs

```csharp
namespace DrawShapes;

class Program
{
    public static void Main(string[] args)
    {
        // Keep the following lines intact
        Console.WriteLine("===========================");
        IDrawable square, circle;

        // Insert your solution here
        // 1. Read the canvas size with the supplied ReadCanvasSize() method

        // 2. Create a new canvas object with the size read from the user

        // 3. Read the square x, y, and side length with ReadSquareProperties()

        // 4. Read the circle x, y, and radius with ReadCircleProperties()

        // 5. Create a new square object with the x, y, and side length above

        // 6. Create a new circle object with the x, y, and radius above

        // 7. Draw the square and circle on the canvas using their Draw(canvas) methods

        // Keep the following lines intact
        canvas.Display();
        Console.WriteLine("===========================");
    }

    public static void ReadSquareProperties(Canvas canvas, out int x, out int y, out int size)
    {
        // Insert your solution here
        // Use Utils.ReadPosition() to read the square position, based on the canvas,
        // using the prompt: "Enter the position of the square in the form x,y: "

        // Use Utils.ReadNonNegativeInteger() to read the square side length,
        // using the prompt: "Enter the side length of the square: "
    }

    public static void ReadCircleProperties(Canvas canvas, out int x, out int y, out int radius)
    {
        // Insert your solution here
        // Use Utils.ReadPosition() to read the circle position, based on the canvas,
        // using the prompt: "Enter the position of the circle in the form x,y: "

        // Use Utils.ReadNonNegativeInteger() to read the circle radius,
        // using the prompt: "Enter the radius of the circle: "
    }

    public static int ReadCanvasSize()
    {
        Console.WriteLine("Enter the canvas size: ");
        int canvasSize;
        while (!int.TryParse(Console.ReadLine(), out canvasSize) || canvasSize <= 0)
        {
            Console.WriteLine("Invalid input. The canvas size must be a positive integer.");
            Console.WriteLine("Enter the canvas size: ");
        }
        return canvasSize;
    }
}
```

### IDrawable.cs

```csharp
/// <summary>
/// Represents a shape that can be drawn on a canvas.
/// </summary>
interface IDrawable {
    // Declare the Draw method below the following XML comment. You will find the Canvas.ContainsPoint(x,y) method useful
    // when implementing this method.
    /// <summary>
    /// Draws the shape on the canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>
}
```

### Square.cs

```csharp
/// <summary>
/// Represents a square that can be drawn on a canvas.
/// </summary>
class Square : IDrawable {
    // Insert the private fields here


    // Implement the Draw method below the following XML comment
    /// <summary>
    /// Draws the square on the canvas. You can do this by looping through the canvas
    /// with a double for loop, and call canvas.SetPoint(x,y) for each point in the square.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>



    // Implement the constructor below the following XML comment
    /// <summary>
    /// Creates a new square with the given side length.
    /// </summary>
    /// <param name="x">The x coordinate of the square's top left corner.</param>
    /// <param name="y">The y coordinate of the square's top left corner.</param>
    /// <param name="radius">The side length of the square.</param>
}
```

### Circle.cs

```csharp
/// <summary>
/// Represents a circle that can be drawn on a canvas.
/// </summary>
class Circle : IDrawable {
    // Insert the private fields here


    // Implement the Draw method below the following XML comment
    /// <summary>
    /// Draws the circle on the canvas.
    /// </summary>
    /// <param name="canvas">The canvas to draw on.</param>


    // Implement the constructor below the following XML comment
    /// <summary>
    /// Creates a new circle with the given radius.
    /// </summary>
    /// <param name="x">The x coordinate of the circle's centre.</param>
    /// <param name="y">The y coordinate of the circle's centre.</param>
    /// <param name="radius">The radius of the circle.</param>
}
```

### Canvas.cs

> **Note:** You should not modify this file as it has been fully implemented for you.

```csharp
/// <summary>
/// Represents a pixel-based canvas where shapes can be drawn by plotting points.
/// </summary>
class Canvas {
    private char[,] canvas;
    public int Size;

    /// <summary>
    /// Plots a point on the canvas at the given coordinates.
    /// </summary>
    /// <param name="x">The x coordinate</param>
    /// <param name="y">The y coordinate</param>
    public void PlotPoint(int x, int y) {
        canvas[y, x] = '#';
    }

    /// <summary>
    /// Creates a new canvas of the given size.
    /// </summary>
    /// <param name="size">The size of the canvas</param>
    public Canvas(int size) {
        canvas = new char[size, size];
        for (int y = 0; y < canvas.GetLength(0); y++) {
            for (int x = 0; x < canvas.GetLength(1); x++) {
                canvas[y, x] = '.';
            }
        }
        Size = size;
    }

    /// <summary>
    /// Checks if the given point is within the canvas.
    /// </summary>
    /// <param name="x">The x coordinate</param>
    /// <param name="y">The y coordinate</param>
    /// <returns>True if the point is within the canvas, false otherwise</returns>
    public bool ContainsPoint(int x, int y) {
        return x >= 0 && y >= 0 && x < canvas.GetLength(1) && y < canvas.GetLength(0);
    }

    /// <summary>
    /// Displays the canvas on the console.
    /// </summary>
    public void Display() {
        Console.WriteLine("The canvas looks like this:");
        Console.WriteLine(new string('-', canvas.GetLength(1)));
        for (int y = 0; y < canvas.GetLength(0); y++) {
            for (int x = 0; x < canvas.GetLength(1); x++) {
                Console.WriteLine(canvas[y, x]);
            }
            Console.WriteLine();
        }
        Console.WriteLine(new string('-', canvas.GetLength(1)));
    }
}
```

### Utils.cs

> **Note:** You should not modify this file as it has been fully implemented for you.

```csharp
/// <summary>
/// A static class containing utility methods for reading inputs from the user.
/// </summary>
static class Utils
{
    /// <summary>
    /// Reads a position x, y from the user, ensuring that it is a valid position on the canvas.
    /// </summary>
    /// <param name="prompt">The prompt to display to the user.</param>
    /// <param name="canvas">The canvas to check the position against.</param>
    /// <param name="x">The x coordinate of the position.</param>
    /// <param name="y">The y coordinate of the position.</param>
    public static void ReadPosition(string prompt, Canvas canvas, out int x, out int y)
    {
        Console.WriteLine(prompt);
        // Get the position from the user
        while (!ParsePosition(Console.ReadLine(), out x, out y) || !canvas.ContainsPoint(x, y))
        {
            Console.WriteLine("Invalid input. The position must be a valid (x,y) point on the canvas.");
            Console.WriteLine("Enter the position in the form x, y: ");
        }
    }

    /// <summary>
    /// Reads a non-negative integer from the user.
    /// </summary>
    /// <param name="prompt">The prompt to display to the user.</param>
    /// <param name="value">The integer value.</param>
    public static void ReadNonNegativeInteger(string prompt, out int value)
    {
        Console.WriteLine(prompt);
        while (!int.TryParse(Console.ReadLine(), out value) || value < 0)
        {
            Console.WriteLine("Invalid input. The value must be a non-negative integer.");
            Console.WriteLine(prompt);
        }
    }

    /// <summary>
    /// Parses a position in the form "x, y" into two integers.
    /// </summary>
    /// <param name="input">The string containing the coordinates</param>
    /// <param name="x">The x coordinate</param>
    /// <param name="y">The y coordinate</param>
    /// <returns>true if the position was successfully parse, false otherwise.</returns>
    /// </summary>
    public static bool ParsePosition(string input, out int x, out int y)
    {
        string[] parts = input.Split(',');
        x = 0; 
        y = 0;
        // There must be two parts
        if (parts.Length != 2) return false;
        // Both parts must be integers
        if (!int.TryParse(parts[0].Trim(), out x)) return false;
        if (!int.TryParse(parts[1].Trim(), out y)) return false;
        return true;
    }
}
```

### File Summary

| Filename | Responsibility | Status |
|:---|:---|:---|
| `Program.cs` | Reads input, creates the canvas and shapes, and draws them | Complete the skeleton |
| `IDrawable.cs` | Declares the `Draw(Canvas canvas)` method | Complete the skeleton |
| `Square.cs` | Draws a square from its top-left corner | Complete the skeleton |
| `Circle.cs` | Draws a circle from its centre | Complete the skeleton |
| `Canvas.cs` | Represents the canvas and displays it | Provided – do not modify |
| `Utils.cs` | Reads and validates user input | Provided – do not modify |

---

## Key Concepts Practised

- Interfaces and interface implementation
- Classes, objects and constructors
- Encapsulation and private fields
- Static and instance methods
- Methods with `out` parameters
- Polymorphism through the `IDrawable` interface
- Counter-controlled loops (nested `for` loops)
- Using `continue` to skip invalid iterations
- Bounds checking with `Canvas.ContainsPoint()`
- Working with 2D coordinate systems
- Input validation loops
- Reading XML-style documentation comments

---

## Expected Learning Outcome

By completing this exercise, you should be able to combine interfaces, classes, static and instance methods, `out` parameters and loops to build a complete program with multiple cooperating components.

You should also understand how to draw shapes on a 2D grid using coordinate calculations, handle out-of-bounds points safely, and validate user input through reusable utility methods.