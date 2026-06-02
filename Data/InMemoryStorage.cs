using System.Collections.Generic;
using ExpenseTracker.API.Models;

namespace ExpenseTracker.API.Data
{
    public static class InMemoryStorage
    {
        public static List<Expense> Expenses = new List<Expense>();
        public static int NextId = 1;
    }
}