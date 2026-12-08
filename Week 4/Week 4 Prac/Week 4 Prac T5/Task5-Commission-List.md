
# Exercise T4Q5 – Commission List

## Overview

Write a C# program that calculates the commission earned by a car sales representative based on the value of their vehicle sales.

The program should read a list of sale prices, calculate the commission earned on each sale according to a predefined commission structure, and display both the individual commissions and the total commission earned.

Commission calculations must use the C# `decimal` data type.

---

## Requirements

### 1. Commission Structure

The commission earned on each vehicle sale is determined by the sale price.

Use the following commission structure:

| Sale Price | Commission Rate |
|:---|:---:|
| $0 – $15,000 | 5% |
| $15,001 – $24,000 | 7% |
| $24,001 and over | 10% |

**Note:** The commission rate depends on the total sale price of each vehicle.

### 2. User Input

Prompt the user to enter the number of sales to be processed using:

```text
Number of sales:
```

Declare a suitable integer collection to store the sale prices.

You may use either:

- An array (`int[]`)
- A list (`List<int>`)

### 3. Read and Store Sale Prices

Use a counter-controlled loop to collect the sale prices.

For each sale:

1. Prompt the user using:

```text
Sale value:
```

2. Read the sale price as an integer.
3. Store the sale price in the sales collection for later processing.

Sale prices will be provided as non-negative integers.

### 4. Calculate Individual Commissions

After collecting all sale prices, display the following separator and heading:

```text
---------------------------
Your commissions:
```

Use another counter-controlled loop to process each sale.

For each sale:

1. Retrieve the sale price from the collection.
2. Determine the appropriate commission rate based on the commission structure.
3. Calculate the commission using the C# `decimal` data type.
4. Display the sale price and its corresponding commission.

Use the following output format:

```text
Commission on sale X = Y
```

Where:

- `X` represents the sale price, formatted as a currency value.
- `Y` represents the calculated commission, also formatted as a currency value.

### 5. Calculate Total Commission

Maintain a running total of all commissions earned.

After processing every sale, display the total commission using:

```text
Total commission = X
```

Where `X` represents the sum of all individual commissions, formatted as a currency value.

---

## Test Plan

The program will be evaluated using different input scenarios to ensure that commission rates are applied correctly and the total commission is calculated accurately.

| Test Case | Input Scenario | Expected Behaviour |
|:---:|:---|:---|
| 1 | Empty input list (zero sales) | Display a total commission of $0.00 |
| 2 | Sale price equal to each commission threshold | Apply the appropriate commission rate |
| 3 | Sale price just greater than each threshold | Apply the next applicable commission rate |
| 4 | Sale price between commission thresholds | Correctly calculate commission using the applicable rate |

### Important Boundary Values

Pay particular attention to the commission thresholds:

| Sale Price | Expected Commission Rate |
|---:|:---:|
| $0 | 5% |
| $15,000 | 5% |
| $15,001 | 7% |
| $24,000 | 7% |
| $24,001 | 10% |

These boundary values are important for ensuring that the conditional statements apply the correct commission rate.

---

## Code Skeleton

### Program.cs

```csharp
using System;
using System.Collections.Generic;

namespace CommissionList
{
    public class Program
    {
        static void Main()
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

- Arrays and collections (`int[]`, `List<int>`)
- Counter-controlled loops (`for`)
- Reading and processing user input
- Conditional statements (`if` / `else if` / `else`)
- Relational and comparison operators
- Decimal data types and precision (`decimal`)
- Percentage calculations
- Running totals and accumulation
- Currency formatting using C# format strings
- Processing multiple records using collections

---

## Expected Learning Outcome

By completing this exercise, you should be able to store and process multiple sales records, apply conditional logic to determine commission rates, perform accurate financial calculations using the `decimal` data type and generate a formatted report containing individual and total commission values.
