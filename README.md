# Personal Expense Tracker API

A lightweight and robust ASP.NET Core Web API built as part of the Week Zero Screening Project.

## Features
- **CRUD Operations:** Manage expenses smoothly (GET, POST, DELETE).
- **Data Validation:** Strict checks on input data (e.g., Title is required, Amount > 0).
- **Bonus Insights Endpoint:** `GET /api/expenses/summary` using LINQ for real-time total spending and category breakdown.
- **Swagger Documentation:** Interactive API testing interface accessible at `/swagger`.
- **Postman Collection:** Ready-to-import Postman collection file included in the root folder.

## How to Run Locally

1. Clone the repository.
2. Navigate to the project directory:
   ```bash
   cd ExpenseTracker.API