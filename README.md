# RefactorTest

A compact .NET 8 refactoring exercise for Senior C# engineers. A small legacy payment and reporting module with intentional design flaws and a passing test suite.

---

## Project Purpose

**RefactorTest** is a **45–60 minute** hands-on assessment. Candidates improve a small, working codebase without changing behavior. All tests must stay green.

| Metric | Target |
|--------|--------|
| Duration | 45–60 minutes |
| Classes | 8 domain/service types |
| Code size | ~500 lines (Core + Api) |
| Major refactoring opportunities | 2–3 |

---

## Solution Overview

| Project | Description |
|---------|-------------|
| `RefactorTest.Core` | Models, in-memory store, repositories, services, exporters |
| `RefactorTest.Api` | Minimal REST API for payments and reports |
| `RefactorTest.Tests` | xUnit tests verifying current behavior |

---

## Business Requirements

### Orders & Payments

- Orders have an amount, status (`Pending`, `Completed`, `Cancelled`), and description.
- Processing payment for a pending order captures the payment and marks the order completed.
- Payment fee is **2.9% + $0.30** on the order amount.
- Cancelled orders cannot be paid.
- Duplicate payment requests for an already-captured order return the existing payment.

### Reports

- **Daily Total** — sum of completed orders for a given date.
- **Order Summary** — details for a single order.
- Reports can be exported as **CSV** (summary and detailed) or **JSON** (summary only).

---

## Setup

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Build

```bash
dotnet build
```

### Run the API

```bash
dotnet run --project src/RefactorTest.Api
```

Swagger UI is available in Development at `/swagger`.

---

## How to Run Tests

```bash
dotnet test
```

All tests assert **current behavior**. Refactoring must preserve it.

---

## Answer Key

> Share with candidates **after** the exercise.

### Major Refactoring Opportunities (2–3)

#### 1. SRP — `PaymentService.ProcessPaymentAsync`

**Issue:** One method validates the order (twice), checks existing payments, calculates fees, persists payment, updates order status, and logs.

**Fix:** Extract `PaymentFeeCalculator` and `PaymentValidator` (or similar). Keep `ProcessPaymentAsync` as thin orchestration.

#### 2. OCP — `ReportService.GenerateAsync`

**Issue:** `if/else` on `ReportType` — adding a new report type requires editing this method.

**Fix:** Introduce `IReportBuilder` (or strategy per `ReportType`) resolved via DI.

#### 3. ISP / LSP — `IReportExporter`

**Issue:** `JsonReportExporter.ExportDetailed` throws `NotSupportedException`. Callers cannot safely use `IReportExporter` without checking format.

**Fix:** Split into `IReportSummaryExporter` and `IReportDetailedExporter`, or use a capability check before calling `ExportDetailed`.

### Secondary Improvements (if time remains)

| Smell | Location | Fix |
|-------|----------|-----|
| Unnecessary DB call | `PaymentService.ProcessPaymentAsync` | Remove duplicate `GetByIdAsync` (lines 52–58). |
| Unnecessary DB call | `ReportService.GenerateAsync` (OrderSummary) | Remove unused `GetAllAsync()` call. |
| Unnecessary DB call | `ReportService.GetDailyTotalAsync` | Remove second `GetByDateAsync` call. |
| Caching opportunity | `ReportService.GetDailyTotalAsync` / `GenerateAsync(DailyTotal)` | Cache daily totals by date (invalidate when orders change). |

### Out of Scope

- Replacing in-memory storage with a real database
- Adding new report types or payment methods
- Full DI overhaul of exporter instantiation in `ReportService.Export`

---

## License

Provided for educational and interview purposes. Use and adapt freely.
