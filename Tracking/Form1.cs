using FinanceTracker;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tracking
{
    public partial class Form1 : Form
    {
        private List<Expense> expenses = new List<Expense>();
        private decimal monthlyLimit = 50000;

        private DataGridView dgv;
        private NumericUpDown nudLimit;
        private ProgressBar progressBar;
        private Label lblRemaining;
        private ComboBox cmbCategory;
        private DateTimePicker dtpMonth;
        private Label lblWarning;

        public Form1()
        {
            InitializeComponent();
            LoadData();
            UpdateBudgetDisplay();
            LogMessage("Приложение запущено");
        }

        private void LoadData()
        {
            string filePath = "Data/expenses.json";
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var data = JsonSerializer.Deserialize<dynamic>(json);
                expenses = JsonSerializer.Deserialize<List<Expense>>(data.GetProperty("Expenses").ToString());
                monthlyLimit = data.GetProperty("MonthlyLimit").GetDecimal();
            }

            if (expenses == null) expenses = new List<Expense>();

            if (!Directory.Exists("Data"))
                Directory.CreateDirectory("Data");

            LoadExpensesToGrid();
        }


        private void SaveData()
        {
            var data = new { Expenses = expenses, MonthlyLimit = monthlyLimit };
            string json = JsonSerializer.Serialize(data);
            File.WriteAllText("Data/expenses.json", json);
        }



        private void LoadExpensesToGrid()
        {
            dataGridViewExpenses.Rows.Clear();

            string selectedCategory = comboBoxCategoryFilter.SelectedItem?.ToString() ?? "Все";
            int month = dateTimePickerMonth.Value.Month;
            int year = dateTimePickerMonth.Value.Year;

            var filteredExpenses = expenses.Where(e => e.Date.Month == month && e.Date.Year == year);

            if (selectedCategory != "Все")
                filteredExpenses = filteredExpenses.Where(e => e.Category == selectedCategory);

            foreach (var expense in filteredExpenses)
            {
                dataGridViewExpenses.Rows.Add(
                    expense.Name,
                    expense.Amount,
                    expense.Category,
                    expense.Date,
                    expense.IsMandatory
                );
            }
        }


        private void UpdateBudgetDisplay()
        {
            int month = dateTimePickerMonth.Value.Month;
            int year = dateTimePickerMonth.Value.Year;

            decimal totalSpent = expenses.Where(e => e.Date.Month == month && e.Date.Year == year).Sum(e => e.Amount);
            decimal remaining = monthlyLimit - totalSpent;
            int percent = monthlyLimit > 0 ? (int)((totalSpent / monthlyLimit) * 100) : 0;

            progressBarBudget.Value = Math.Min(percent, 100);

            labelRemaining.Text = $"Остаток: {remaining:N0} руб. | Потрачено: {totalSpent:N0} / {monthlyLimit:N0} руб.";

            if (totalSpent > monthlyLimit)
            {
                labelWarning.Text = $"ПРЕВЫШЕНИЕ БЮДЖЕТА на {totalSpent - monthlyLimit:N0} руб.!";
                labelWarning.BackColor = System.Drawing.Color.Red;
                labelWarning.ForeColor = System.Drawing.Color.White;
                LogMessage($"Превышение бюджета на {totalSpent - monthlyLimit:N0} руб.");
            }
            else
            {
                labelWarning.Text = "Бюджет в норме";
                labelWarning.BackColor = System.Drawing.Color.LightGreen;
                labelWarning.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void labelWarning_Click(object sender, EventArgs e)
        {

        }


        private void numericUpDownLimit_ValueChanged(object sender, EventArgs e)
        {

            decimal oldLimit = monthlyLimit;
            monthlyLimit = numericUpDownLimit.Value;
            LogMessage($"Изменение лимита: {oldLimit} → {monthlyLimit}");
            UpdateBudgetDisplay();
            SaveData();
        }

        private void comboBoxCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

            LoadExpensesToGrid();
        }

        private void dateTimePickerMonth_ValueChanged(object sender, EventArgs e)
        {

            LoadExpensesToGrid();
            UpdateBudgetDisplay();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridViewExpenses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите расход для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rowIndex = dataGridViewExpenses.SelectedRows[0].Index;
            int month = dateTimePickerMonth.Value.Month;
            int year = dateTimePickerMonth.Value.Year;
            string selectedCategory = comboBoxCategoryFilter.SelectedItem?.ToString() ?? "Все";

            var filteredExpenses = expenses.Where(exp => exp.Date.Month == month && exp.Date.Year == year);
            if (selectedCategory != "Все")
                filteredExpenses = filteredExpenses.Where(exp => exp.Category == selectedCategory);

            var expenseToEdit = filteredExpenses.ToList()[rowIndex];

            EditForm editForm = new EditForm(expenseToEdit);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                expenseToEdit.Name = editForm.NewExpense.Name;
                expenseToEdit.Amount = editForm.NewExpense.Amount;
                expenseToEdit.Category = editForm.NewExpense.Category;
                expenseToEdit.Date = editForm.NewExpense.Date;
                expenseToEdit.IsMandatory = editForm.NewExpense.IsMandatory;

                LoadExpensesToGrid();
                UpdateBudgetDisplay();
                SaveData();
                LogMessage($"Отредактирован расход: {expenseToEdit.Name}");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridViewExpenses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите расход для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранный расход?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int rowIndex = dataGridViewExpenses.SelectedRows[0].Index;
                int month = dateTimePickerMonth.Value.Month;
                int year = dateTimePickerMonth.Value.Year;
                string selectedCategory = comboBoxCategoryFilter.SelectedItem?.ToString() ?? "Все";

                var filteredExpenses = expenses.Where(x => x.Date.Month == month && x.Date.Year == year);
                if (selectedCategory != "Все")
                    filteredExpenses = filteredExpenses.Where(x => x.Category == selectedCategory);

                var expenseToDelete = filteredExpenses.ToList()[rowIndex];
                expenses.Remove(expenseToDelete);

                LoadExpensesToGrid();
                UpdateBudgetDisplay();
                SaveData();
                LogMessage($"Удален расход: {expenseToDelete.Name}");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int month = dateTimePickerMonth.Value.Month;
            int year = dateTimePickerMonth.Value.Year;
            int count = expenses.Count(ex => ex.Date.Month == month && ex.Date.Year == year);

            if (count == 0)
            {
                MessageBox.Show($"Нет расходов за {dateTimePickerMonth.Value:MMMM yyyy}",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"Удалить все {count} расход(ов) за {dateTimePickerMonth.Value:MMMM yyyy}?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                expenses.RemoveAll(ex => ex.Date.Month == month && ex.Date.Year == year);
                LoadExpensesToGrid();
                UpdateBudgetDisplay();
                SaveData();
                LogMessage($"Очищены все траты за {dateTimePickerMonth.Value:MMMM yyyy}");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var statistics = expenses.GroupBy(ex => ex.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(ex => ex.Amount) })
                .OrderByDescending(s => s.Total);

            string message = "📊 СТАТИСТИКА ПО КАТЕГОРИЯМ\n\n";
            foreach (var stat in statistics)
            {
                message += $"• {stat.Category}: {stat.Total:N0} руб.\n";
            }

            decimal totalAll = expenses.Sum(ex => ex.Amount);
            message += $"\n━━━━━━━━━━━━━━━━━━━━\n";
            message += $"ИТОГО: {totalAll:N0} руб.";

            if (expenses.Count > 0)
            {
                message += $"\n\nВсего операций: {expenses.Count}";
            }

            MessageBox.Show(message, "Статистика расходов",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void LogMessage(string message)
        {
            string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}{Environment.NewLine}";
            File.AppendAllText("Data/budget_log.txt", logEntry);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveData();
            LogMessage("Приложение закрыто");
            base.OnFormClosing(e);
        }
    }
}