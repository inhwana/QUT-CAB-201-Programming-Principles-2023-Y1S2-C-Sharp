
# Exercise T4Q6 – pH Indicator

## Overview

Create a C# program that simulates the behaviour of different pH indicators.

A pH indicator is a substance that changes colour depending on the pH level of a solution. Different indicators produce different colours at different pH levels.

The program should use **interfaces and classes** to represent three different types of pH indicators:

- `Litmus`
- `Turmeric`
- `UniversalIndicator`

Each indicator must implement a shared interface called `IPHIndicator`, which defines methods for setting the pH value and retrieving the corresponding colour.

---

## Requirements

### 1. IPHIndicator Interface

Define an interface named `IPHIndicator` containing the following methods:

```csharp
void SetPH(double ph);
string GetColor();
```

The interface must define:

- `SetPH(double ph)` – Sets the pH value of the indicator.
- `GetColor()` – Returns the colour displayed by the indicator based on its current pH value.

Each implementing class must:

- Implement the `IPHIndicator` interface.
- Maintain a private field called `ph`.
- Use the `SetPH()` method to assign the supplied pH value to the private field.
- Use the `GetColor()` method to determine and return the appropriate colour.

### 2. Litmus Class

Create a class named `Litmus` that implements the `IPHIndicator` interface.

The colour displayed by litmus paper depends on the following pH ranges:

| pH Range | Colour |
|:---|:---|
| Less than 4.5 | Red |
| Greater than or equal to 4.5 and less than 8.3 | Purple |
| Greater than or equal to 8.3 | Blue |

### 3. Turmeric Class

Create a class named `Turmeric` that implements the `IPHIndicator` interface.

The colour displayed by turmeric depends on the following pH ranges:

| pH Range | Colour |
|:---|:---|
| Less than 11 | Vermilion |
| Greater than or equal to 11 | Yellow |

### 4. UniversalIndicator Class

Create a class named `UniversalIndicator` that implements the `IPHIndicator` interface.

The colour displayed by the universal indicator depends on the following pH ranges:

| pH Range | Colour |
|:---|:---|
| Less than 2 | Red |
| Greater than or equal to 2 and less than 4 | Orange |
| Greater than or equal to 4 and less than 6 | Yellow |
| Greater than or equal to 6 and less than 8 | Green |
| Greater than or equal to 8 and less than 10 | Blue |
| Greater than or equal to 10 and less than 12 | Indigo |
| Greater than or equal to 12 | Violet |

---

## Main Program

### 1. User Input and Validation

Prompt the user to enter a pH value using the following message:

```text
Enter the pH value of your solution:
```

The program must:

1. Read the user's input.
2. Attempt to parse the input as a `double`.
3. If the input cannot be parsed, display:

```text
Invalid input.
```

4. Continue prompting the user until a valid numerical value is entered.

### 2. Create Indicator Instances

Declare three variables using the `IPHIndicator` interface type:

```csharp
IPHIndicator litmus, turmeric, universal;
```

Create an instance of each indicator class and assign it to the corresponding variable:

- `Litmus`
- `Turmeric`
- `UniversalIndicator`

Although the variables are declared using the `IPHIndicator` interface, they can reference instances of these classes because each class implements the interface.

### 3. Set the pH Values

Use the `SetPH()` method to assign the user's pH value to each indicator instance.

All three indicators should receive the same pH value.

### 4. Display Indicator Colours

Use the `GetColor()` method to retrieve the colour returned by each indicator.

Display the results using the following messages:

**Litmus:**

```text
The litmus paper turns {color} under this pH.
```

**Turmeric:**

```text
The turmeric solution turns {color} under this pH.
```

**Universal Indicator:**

```text
The universal indicator turns {color} under this pH.
```

---

## Test Plan

The program will be evaluated using different pH values and input scenarios to ensure that each indicator returns the correct colour.

| Test Case | Input Scenario | Expected Behaviour |
|:---:|:---|:---|
| 1 | Low pH value (e.g. `3.2`) | Correctly identify the colours for an acidic solution |
| 2 | High pH value (e.g. `10.5`) | Correctly identify the colours for an alkaline solution |
| 3 | Mid-range pH value (e.g. `6.9`) | Correctly identify the colours for a near-neutral solution |
| 4 | Boundary values (e.g. `4.5`, `11.0`, `2.0`) | Correctly handle the indicator pH thresholds |
| 5 | Invalid input (e.g. non-numeric text) | Display an error and prompt the user again |

### Important Boundary Values

Pay particular attention to the following thresholds when implementing the conditional statements:

| Indicator | Boundary Value | Expected Colour |
|:---|---:|:---|
| Litmus | 4.5 | Purple |
| Litmus | 8.3 | Blue |
| Turmeric | 11.0 | Yellow |
| Universal Indicator | 2.0 | Orange |
| Universal Indicator | 4.0 | Yellow |
| Universal Indicator | 6.0 | Green |
| Universal Indicator | 8.0 | Blue |
| Universal Indicator | 10.0 | Indigo |
| Universal Indicator | 12.0 | Violet |

---

## Example Program Run

**Input:**

```text
===========================
Enter the pH value of your solution:
6.7
```

**Output:**

```text
The litmus paper turns Purple under this pH.
The turmeric solution turns Vermilion under this pH.
The universal indicator turns Green under this pH.
===========================
```

---

## Code Skeleton

### Program.cs

```csharp
namespace PHIndicator;

class Program
{
    static void Main(string[] args)
    {
        // Keep the following line intact
        Console.WriteLine("===========================");

        IPHIndicator litmus, turmeric, universal;

        // Prompt user for pH value (a double) using:
        // "Enter the pH value of your solution:"

        // If the user enters anything that cannot be parsed
        // to a double, print "Invalid input." and prompt again.

        // Create an instance of Litmus, Turmeric
        // and UniversalIndicator.

        // Set the pH value of the three instances
        // using their respective SetPH() methods.

        // Print the colour of the three instances:
        // "The litmus paper turns {color} under this pH."
        // "The turmeric solution turns {color} under this pH."
        // "The universal indicator turns {color} under this pH."

        // Keep the following line intact
        Console.WriteLine("===========================");
    }
}
```

### IPHIndicator.cs

```csharp
namespace PHIndicator;

interface IPHIndicator
{
    // Insert your solution here.
}
```

### Additional Classes to Create

Unlike the previous exercises, this task does not provide skeleton code for every class.

You will need to create the following files yourself:

| Filename | Responsibility |
|:---|:---|
| `Litmus.cs` | Implements the litmus indicator behaviour |
| `Turmeric.cs` | Implements the turmeric indicator behaviour |
| `UniversalIndicator.cs` | Implements the universal indicator behaviour |

Each class must implement the `IPHIndicator` interface.

---

## Key Concepts Practised

- Interfaces and interface implementation
- Classes and objects
- Encapsulation and private fields
- Public methods and access modifiers
- Polymorphism
- Method implementation and overriding interface members
- Variables and the `double` data type
- Input validation using `double.TryParse()`
- Sentinel-free input validation loops
- Conditional statements (`if` / `else if` / `else`)
- Comparison operators (`<`, `>=`)
- Returning values from methods
- Object instantiation and interface references

---

## Expected Learning Outcome

By completing this exercise, you should be able to define and implement interfaces, create multiple classes that share a common contract, encapsulate data using private fields and use polymorphism to interact with different objects through a shared interface.

You should also understand how to validate numerical input and use conditional logic to determine outputs based on predefined ranges.
