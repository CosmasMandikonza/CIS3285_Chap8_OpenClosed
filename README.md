# CIS 3285 Chapter 8: Open/Closed Principle

This repository contains two teaching examples targeting **.NET 10**:

- **AbstractTrader** — updated for **Assignment 11** to use the `ITradeProcessor` interface instead of an abstract base class. The interface declares only `void ProcessTrades(Stream stream)`. `TradeProcessorVersion1` and `TradeProcessorVersion2` implement the interface and each contain their own `ProcessTrades` and `LogMessage` methods.
- **VirtualTrader** — the original virtual-method example, intentionally unchanged.
- **VirtualTraderTests** — the preexisting tests for the VirtualTrader example.
- **AbstractTraderTests** — focused tests for the Assignment 11 interface and both implementations.

## Assignment 11 — What changed

The previous `AbstractTrader/TradeProcessor.cs` abstract class has been replaced by `AbstractTrader/ITradeProcessor.cs`. The processor implementations no longer use `override`, `abstract` or `virtual` method descriptors. The application's `Program.cs` uses an `ITradeProcessor` variable so it can select either version without changing the code that calls `ProcessTrades()`.

## Build and verify

From the repository root, with the **.NET 10 SDK** installed:

```powershell
dotnet restore CIS3285_Chap8_OpenClosed.sln
dotnet build CIS3285_Chap8_OpenClosed.sln --no-restore
dotnet test AbstractTraderTests/AbstractTraderTests.csproj
```

The GitHub Actions workflow `Assignment 11 — Interface refactor verification` runs these checks automatically on the assignment branch and its pull request.

## Run

```powershell
dotnet run --project AbstractTrader/AbstractTrader.csproj
dotnet run --project VirtualTrader/VirtualTrader.csproj
```

Both console applications use `Console.ReadKey()` to wait for a key before exiting.

**Submission:** Submit the pull request for the Part 1 code changes plus the separate Word document with the three Part 2 answers.
