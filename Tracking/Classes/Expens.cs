using System;

namespace FinanceTracker
{
    public class Expense
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public bool IsMandatory { get; set; }
    }
}