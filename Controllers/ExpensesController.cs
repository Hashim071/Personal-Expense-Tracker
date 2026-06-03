using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.API.Models;
using ExpenseTracker.API.Data;
using System;
using System.Linq;

namespace ExpenseTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpensesController : ControllerBase
    {
        // 1. GET /api/expenses - Return all expenses
        [HttpGet]
        public IActionResult GetAll()
        {
            // Runtime list se saare expenses return karega status 200 ke sath
            return Ok(InMemoryStorage.Expenses); // Status 200
        }

        // 2. POST /api/expenses - Add and Validate new expense
        [HttpPost]
        public IActionResult Create([FromBody] Expense newExpense)
        {
            // Validation: Title khali nahi hona chahiye
            if (string.IsNullOrWhiteSpace(newExpense.Title))
            {
                return BadRequest(new { error = "Title is required and cannot be empty." }); // Status 400
            }

            // Validation: Amount 0 se barhi honi chahiye
            if (newExpense.Amount <= 0)
            {
                return BadRequest(new { error = "Amount must be greater than zero." }); // Status 400
            }

            // Auto-increment Id lagana aur data save karna
            newExpense.Id = InMemoryStorage.NextId++;
            newExpense.CreatedAt = DateTime.Now;
            
            InMemoryStorage.Expenses.Add(newExpense);

            // On success return saved expense with status 201
            return CreatedAtAction(nameof(GetAll), new { id = newExpense.Id }, newExpense); 
        }

        // 3. DELETE /api/expenses/{id} - Remove expense
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            // List me se id dhoondna
            var expense = InMemoryStorage.Expenses.FirstOrDefault(e => e.Id == id);

            // Agar id na miley to status 404
            if (expense == null)
            {
                return NotFound(new { error = $"Expense with ID {id} does not exist." }); // Status 404
            }

            // List se remove karna
            InMemoryStorage.Expenses.Remove(expense);

            // Return status 204 on success
            return NoContent(); 
        }
    }
}