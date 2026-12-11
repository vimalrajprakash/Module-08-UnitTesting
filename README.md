# Module 8 – Unit Testing Using xUnit

## Shopping Cart Discount Calculator

### Project Overview

This project demonstrates unit testing in C# using the xUnit testing framework. It implements a shopping cart discount calculator and verifies its functionality using automated unit tests.

### Objectives

- Understand unit testing in .NET.
- Implement automated tests using xUnit.
- Understand the Arrange, Act and Assert pattern.
- Validate discount calculations.
- Verify exception handling for invalid inputs.
- Improve software reliability and maintainability.

### Technologies Used

- C#
- .NET SDK
- xUnit
- Git
- GitHub

### Business Logic

The DiscountCalculator class calculates the final payable price after applying a percentage discount.

Formula:

Discount Amount = Original Price × Discount Percentage / 100

Final Price = Original Price - Discount Amount

### Validation Rules

- Original price cannot be negative.
- Discount percentage must be between 0 and 100.
- Invalid inputs throw an ArgumentException.

### Unit Test Scenarios

| Test Case | Input | Expected Result |
|---|---|---|
| Standard Discount | Price: 1000, Discount: 10% | 900 |
| Zero Discount | Price: 1000, Discount: 0% | 1000 |
| Invalid Discount | Price: 1000, Discount: 120% | ArgumentException |
| Negative Price | Price: -1000, Discount: 10% | ArgumentException |

The negative-price test is an additional scenario covering the calculator's price validation rule.

### Testing Concepts Implemented

- Fact attribute
- Assert.Equal()
- Assert.Throws()
- Arrange, Act and Assert pattern
- Exception testing
- Project references

### Project Structure

| File | Description |
|---|---|
| ShoppingApp/DiscountCalculator.cs | Discount calculation business logic |
| ShoppingApp/ShoppingApp.csproj | Class library configuration |
| ShoppingApp.Tests/DiscountCalculatorTests.cs | xUnit test cases |
| ShoppingApp.Tests/ShoppingApp.Tests.csproj | Test project configuration |
| Module08 solution file | Solution configuration |
| README.md | Project documentation |
| .gitignore | Git exclusion rules |

### Execution Steps

1. Install the .NET SDK.
2. Clone the repository.
3. Open the project root directory in Command Prompt.
4. Execute `dotnet restore`.
5. Execute `dotnet build`.
6. Execute `dotnet test`.

### Detailed Test Execution

Run:

`dotnet test --logger "console;verbosity=detailed"`

### Expected Test Results

- Total tests: 4
- Passed: 4
- Failed: 0
- Skipped: 0
- Expected pass percentage: 100%

### Conclusion

This project demonstrates how automated unit testing helps developers verify business logic, detect incorrect calculations and validate exception handling using the xUnit testing framework.

### Author

VIMALRAJ P
