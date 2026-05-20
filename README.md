# FizzBuzz Challenge

## Overview

This project is a simple implementation of the classic FizzBuzz programming exercise using C# and .NET 10.

The solution was intentionally designed to demonstrate clean code practices, readability, maintainability, and automated testing rather than unnecessary complexity.

---

# Project Structure

```text
FizzBuzz/
│
├── src/
│   └── FizzBuzz.Console/
│
├── tests/
│   └── FizzBuzz.Tests/
│
└── FizzBuzz.sln
```

- `FizzBuzz.Console`  
  Contains the console application and FizzBuzz business logic.

- `FizzBuzz.Tests`  
  Contains automated unit tests for validating application behavior.

---

# Technologies & Dependencies

## Framework
- .NET 10

## Development Tools
- Visual Studio 2026
- VS Code (optional)

## Testing Framework
- xUnit

## Language
- C#

---

# Prerequisites

Before running the project, ensure the following are installed:

- .NET 10 SDK
- Visual Studio 2026 or VS Code

---

# How to Run the Application

## Using Visual Studio 2026

1. Open `FizzBuzz.sln`
2. Set `FizzBuzz.Console` as the startup project
3. Press `F5` or click **Run**

---

## Using Command Line

Navigate to the solution root folder and run:

```bash
dotnet run --project src/FizzBuzz.Console
```

---

# How to Run Tests

From the solution root folder:

```bash
dotnet test
```

This will execute all unit tests in the `FizzBuzz.Tests` project.

---

# Engineering Practices Demonstrated

## 1. Separation of Concerns

The FizzBuzz logic was separated from the application entry point (`Program.cs`) into its own service class. This improves readability, maintainability, and testability.

---

## 2. Automated Testing

Unit tests were implemented using xUnit to verify expected behavior and reduce regression risk.

Parameterized tests were used to keep test cases concise and easy to extend.

---

## 3. Readability and Maintainability

The solution prioritizes:
- Clear naming
- Simple structure
- Minimal complexity
- Easy onboarding for other developers

The implementation intentionally avoids unnecessary abstractions or overengineering for a small exercise.

---

# Tradeoffs & Design Decisions

For this exercise, additional patterns such as dependency injection, interfaces, or advanced architecture were intentionally avoided to keep the solution lightweight and easy to understand.

In a larger production application, these patterns may become beneficial as complexity grows.
