
# Exercise T4Q3 – Median Temperature

## Overview

Write a C# program that uses a **sentinel-controlled loop** to read a sequence of floating-point temperature readings into a list, then calculates and displays the median value.

The program should use a `List<double>` to store the temperature readings and determine the median after all inputs have been collected.

### What is the Median?

The median is the middle value in a sorted sequence of numbers.

- If the number of elements is odd, the median is the middle element.
- If the number of elements is even, the median is the average of the two middle elements.

For example:

**Odd number of elements:**

```text
10, 20, 30
Median = 20
```

**Even number of elements:**

```text
10, 20, 30, 40
Median = (20 + 30) / 2 = 25
```

---

## Requirements

### 1. Initialise the List

Declare and initialise a list of double-precision floating-point values to store the temperature readings.

Use:

```csharp
List<double>
```

### 2. User Input and Sentinel-Controlled Loop

Prompt the user to enter temperature readings using the following message:

```text
Please enter a temperature reading, or 99999999 to finish:
```

The program must:

- Continuously prompt the user for temperature readings.
- Read each input as a floating-point value.
- Add each valid temperature reading to the list.
- Stop collecting readings when the sentinel value `99999999` is entered.
- Exclude the sentinel value from the list.

### 3. Handle an Empty List

If the list contains no temperature readings, display the following error message:

```text
Median is not defined for an empty list.
```

Otherwise, proceed with the median calculation.

### 4. Sort the List

Before calculating the median, sort the temperature readings in ascending order.

For example:

```text
Original:  30, 10, 40, 20
Sorted:    10, 20, 30, 40
```

### 5. Calculate the Median

Let:

- `x` represent the sorted list.
- `n` represent the number of elements in the list.

The median is calculated differently depending on whether the number of elements is odd or even.

**Odd number of elements:**

If `n` is odd:

```csharp
median = x[n / 2];
```

**Even number of elements:**

If `n` is even:

```csharp
median = (x[n / 2] + x[n / 2 - 1]) / 2;
```

**Important:** C# list indexing starts at `0`, so the middle element is accessed using `n / 2` when the number of elements is odd.

### 6. Display the Result

Display the calculated median using the following message:

```text
The median is M degrees.
```

Replace `M` with the calculated median value, formatted to **two decimal places**.

For example:

```text
The median is 25.00 degrees.
```

---

## Test Plan

The program will be evaluated using different input scenarios to ensure that the median is calculated correctly.

| Test Case | Input Scenario | Expected Behaviour |
|:---:|:---|:---|
| 1 | Empty list | Display an error message indicating that the median is undefined |
| 2 | List containing a single element | The median should equal that element |
| 3 | List containing an odd number of elements | Return the middle element after sorting |
| 4 | List containing an even number of elements | Return the average of the two middle elements |

---

## Code Skeleton

### Program.cs

```csharp
using System;
using System.Collections.Generic;

namespace MedianTemperature
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Keep the following line intact
            Console.WriteLine("===========================");

            // Insert your solution here.

            // Keep the following line intact
            Console.WriteLine("===========================");
        }
    }
}
```

---

## Key Concepts Practised

- Lists and collection initialisation (`List<double>`)
- Floating-point numbers and the `double` data type
- Sentinel-controlled loops
- User input and type conversion
- Adding elements to a list using `Add()`
- Sorting collections using `Sort()`
- List indexing and accessing elements
- Conditional statements (`if` / `else`)
- Modulo operator (`%`) for checking odd and even numbers
- Mathematical calculations
- String formatting and precision using `F2`

---

## Expected Learning Outcome

By completing this exercise, you should be able to use a sentinel-controlled loop to collect user input, store values in a list, sort a collection and calculate the median using conditional logic and list indexing.

You should also understand how to handle empty collections and format numerical output to a specified decimal precision.
