# C# Daily Lab Practice

A collection of small C# console applications and exercises for practicing fundamental programming, object-oriented programming, arrays, matrices, inheritance, and polymorphism.

## Projects

### `DailyLabPractice`

Exercises focused on arrays and basic problem solving, including searching, array manipulation, duplicate removal, occurrence counting, two-dimensional and jagged arrays, matrix operations, vowel counting, sums, and averages.

### `OOPSLabPractice`

Exercises covering classes, fields, constructors, static and base constructors, inheritance, method overloading, `ToString()` overrides, tuples, `ref`, `in`, and `out` parameters.

### `InheritancePoly`

Exercises covering inheritance and polymorphism, including constructor behavior, method and operator overloading, `params` methods, and matrix operations.

## Requirements

- .NET 10 SDK
- Visual Studio 2026 or another IDE/editor with .NET 10 support

Verify the installed SDK with:

```powershell
dotnet --version
```

## Build

Build the complete solution from the repository root:

```powershell
dotnet build DailyLabPractice.slnx
```

To build an individual project:

```powershell
dotnet build .\DailyLabPractice\DailyLabPractice.csproj
dotnet build .\OOPSLabPractice\OOPSLabPractice.csproj
dotnet build .\InheritancePoly\InheritancePoly.csproj
```

## Run

Run an individual project from the repository root:

```powershell
dotnet run --project .\DailyLabPractice\DailyLabPractice.csproj
dotnet run --project .\OOPSLabPractice\OOPSLabPractice.csproj
dotnet run --project .\InheritancePoly\InheritancePoly.csproj
```

Each project is configured as a console application with a selected startup class. To try another exercise, update the `StartupObject` in the relevant `.csproj` file or run the desired class from Visual Studio.

## Repository structure

```text
.
├── DailyLabPractice/
├── OOPSLabPractice/
├── InheritancePoly/
└── DailyLabPractice.slnx
```

These examples are intended for learning and experimentation. Individual exercises may contain alternative implementations or commented-out practice code.
