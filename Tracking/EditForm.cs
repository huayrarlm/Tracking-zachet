using FinanceTracker;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tracking
{
    public partial class EditForm : Form
    {

        public Expense NewExpense { get; private set; }


        public EditForm(Expense editExpense = null)
        {
            InitializeComponent();

            // Заполняем категории
            comboBoxCategory.Items.AddRange(new string[] { "Еда", "Транспорт", "Развлечения", "Здоровье", "Остальное" });
            comboBoxCategory.SelectedIndex = 0;

            if (editExpense != null)
            {
                this.Text = "Редактирование расхода";
                textBoxName.Text = editExpense.Name;
                numericUpDownAmount.Value = editExpense.Amount;
                comboBoxCategory.SelectedItem = editExpense.Category;
                dateTimePickerDate.Value = editExpense.Date;
                checkBoxMandatory.Checked = editExpense.IsMandatory;
            }
            else
            {
                this.Text = "Добавление расхода";
                dateTimePickerDate.Value = DateTime.Today;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите название траты!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxName.Focus();
                return;
            }

            if (numericUpDownAmount.Value <= 0)
            {
                MessageBox.Show("Сумма должна быть больше 0!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                numericUpDownAmount.Focus();
                return;
            }

            if (comboBoxCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                comboBoxCategory.Focus();
                return;
            }

            NewExpense = new Expense
            {
                Name = textBoxName.Text.Trim(),
                Amount = numericUpDownAmount.Value,
                Category = comboBoxCategory.SelectedItem.ToString(),
                Date = dateTimePickerDate.Value,
                IsMandatory = checkBoxMandatory.Checked
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
