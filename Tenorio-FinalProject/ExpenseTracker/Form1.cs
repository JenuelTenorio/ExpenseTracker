using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace ExpenseTracker
{
    public partial class Form1 : Form
    {
        private List<Expense> expenses = new List<Expense>();
        private string xmlPath = "expenses.xml";
        private double remainingBudget = 0;
        private bool budgetIsSet = false;

        public Form1()
        {
            InitializeComponent();
            InitializeXmlFile();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblTotal.Text = "Total: ₱0";

            if (cboCategory.Items.Count == 0)
            {
                cboCategory.Items.Add("Food");
                cboCategory.Items.Add("Transportation");
                cboCategory.Items.Add("School");
                cboCategory.Items.Add("Bills");
                cboCategory.Items.Add("Shopping");
                cboCategory.Items.Add("Others");
            }

            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            LoadExpensesFromXml();
            LoadBudgetFromXml();
        }
        private void InitializeXmlFile()
        {
            if (!File.Exists(xmlPath))
            {
                XmlDocument doc = new XmlDocument();

                XmlDeclaration declaration = doc.CreateXmlDeclaration("1.0", "utf-8", null);
                doc.AppendChild(declaration);

                XmlElement root = doc.CreateElement("expenses");
                root.SetAttribute("remainingBudget", "0");
                root.SetAttribute("budgetIsSet", "False");
                doc.AppendChild(root);

                doc.Save(xmlPath);
            }
        }

        private void SaveExpenseToXml(Expense expense)
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(xmlPath);

            XmlElement root = doc.DocumentElement;

            XmlElement expenseElement = doc.CreateElement("expense");

            XmlElement nameElement = doc.CreateElement("name");
            nameElement.InnerText = expense.name;
            expenseElement.AppendChild(nameElement);

            XmlElement categoryElement = doc.CreateElement("category");
            categoryElement.InnerText = expense.category;
            expenseElement.AppendChild(categoryElement);

            XmlElement amountElement = doc.CreateElement("amount");
            amountElement.InnerText = expense.amount.ToString();
            expenseElement.AppendChild(amountElement);

            XmlElement dateElement = doc.CreateElement("date");
            dateElement.InnerText = expense.date;
            expenseElement.AppendChild(dateElement);

            XmlElement notesElement = doc.CreateElement("notes");
            notesElement.InnerText = expense.notes;
            expenseElement.AppendChild(notesElement);

            root.AppendChild(expenseElement);

            doc.Save(xmlPath);
        }

        private void LoadExpensesFromXml()
        {
            expenses.Clear();

            XmlDocument doc = new XmlDocument();
            doc.Load(xmlPath);

            XmlElement root = doc.DocumentElement;

            foreach (XmlNode expenseNode in root.ChildNodes)
            {
                string name = expenseNode["name"].InnerText;
                string category = expenseNode["category"].InnerText;
                double amount = double.Parse(expenseNode["amount"].InnerText);
                string date = expenseNode["date"].InnerText;

                string notes = "";

                if (expenseNode["notes"] != null)
                {
                    notes = expenseNode["notes"].InnerText;
                }

                Expense expense = new Expense(name, category, amount, date, notes);
                expenses.Add(expense);
            }

            RefreshExpenseDisplay();
        }

        private void RefreshExpenseDisplay()
        {
            lstExpenses.Items.Clear();

            double total = 0;

            foreach (Expense expense in expenses)
            {
                lstExpenses.Items.Add(expense.GetDescription());
                total += expense.amount;
            }

            lblTotal.Text = "Total: ₱" + total;
        }

        private void RefreshBudgetDisplay()
        {
            if (budgetIsSet)
            {
                lblBudgetRemaining.Text = "Remaining Budget: ₱" + remainingBudget;
            }
            else
            {
                lblBudgetRemaining.Text = "Budget: Not set";
            }
        }

        private void SaveAllExpensesToXml()
        {
            XmlDocument doc = new XmlDocument();

            XmlDeclaration declaration = doc.CreateXmlDeclaration("1.0", "utf-8", null);
            doc.AppendChild(declaration);

            XmlElement root = doc.CreateElement("expenses");
            root.SetAttribute("remainingBudget", remainingBudget.ToString());
            root.SetAttribute("budgetIsSet", budgetIsSet.ToString());
            doc.AppendChild(root);

            foreach (Expense expense in expenses)
            {
                XmlElement expenseElement = doc.CreateElement("expense");

                XmlElement nameElement = doc.CreateElement("name");
                nameElement.InnerText = expense.name;
                expenseElement.AppendChild(nameElement);

                XmlElement categoryElement = doc.CreateElement("category");
                categoryElement.InnerText = expense.category;
                expenseElement.AppendChild(categoryElement);

                XmlElement amountElement = doc.CreateElement("amount");
                amountElement.InnerText = expense.amount.ToString();
                expenseElement.AppendChild(amountElement);

                XmlElement dateElement = doc.CreateElement("date");
                dateElement.InnerText = expense.date;
                expenseElement.AppendChild(dateElement);

                root.AppendChild(expenseElement);
            }

            doc.Save(xmlPath);
        }

        private void LoadBudgetFromXml()
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(xmlPath);

            XmlElement root = doc.DocumentElement;

            if (root.HasAttribute("remainingBudget"))
            {
                double.TryParse(root.GetAttribute("remainingBudget"), out remainingBudget);
            }
            else
            {
                remainingBudget = 0;
                root.SetAttribute("remainingBudget", "0");
            }

            if (root.HasAttribute("budgetIsSet"))
            {
                bool.TryParse(root.GetAttribute("budgetIsSet"), out budgetIsSet);
            }
            else
            {
                budgetIsSet = false;
                root.SetAttribute("budgetIsSet", "False");
            }

            doc.Save(xmlPath);
            RefreshBudgetDisplay();
        }

        private void SaveBudgetToXml()
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(xmlPath);

            XmlElement root = doc.DocumentElement;
            root.SetAttribute("remainingBudget", remainingBudget.ToString());
            root.SetAttribute("budgetIsSet", budgetIsSet.ToString());

            doc.Save(xmlPath);

            RefreshBudgetDisplay();
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            if (txtExpenseName.Text == "")
            {
                MessageBox.Show("Please enter an expense name.");
                return;
            }

            if (cboCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            double amount;

            if (!double.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("Please enter a valid amount.");
                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show("Amount must be greater than 0.");
                return;
            }

            string name = txtExpenseName.Text;
            string category = cboCategory.Text;
            string date = dtpExpenseDate.Value.ToShortDateString();
            string notes = txtNotes.Text;

            Expense expense = new Expense(name, category, amount, date, notes);

            if (budgetIsSet && amount > remainingBudget)
            {
                MessageBox.Show("You do not have enough remaining budget for this expense.");
                return;
            }

            expenses.Add(expense);
            SaveExpenseToXml(expense);

            if (budgetIsSet)
            {
                remainingBudget -= amount;
                SaveBudgetToXml();
            }

            RefreshExpenseDisplay();

            txtExpenseName.Clear();
            txtAmount.Clear();
            txtNotes.Clear();
            cboCategory.SelectedIndex = -1;

            MessageBox.Show("Expense added successfully.");
        }

        private void ViewExpensesByDate()
        {
            lstExpenses.Items.Clear();

            string selectedDate = dtpViewDate.Value.ToShortDateString();
            double total = 0;

            foreach (Expense expense in expenses)
            {
                if (expense.date == selectedDate)
                {
                    lstExpenses.Items.Add(expense.GetDescription());
                    total += expense.amount;
                }
            }

            lblTotal.Text = "Total for " + selectedDate + ": ₱" + total;
        }
        private void btnDeleteExpense_Click(object sender, EventArgs e)
        {
            if (lstExpenses.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an expense to delete.");
                return;
            }

            int index = lstExpenses.SelectedIndex;

            if (budgetIsSet)
            {
                remainingBudget += expenses[index].amount;
            }

            expenses.RemoveAt(index);

            SaveAllExpensesToXml();
            SaveBudgetToXml();

            RefreshExpenseDisplay();

            MessageBox.Show("Expense deleted.");
        }


        private void btnLoadExpenses_Click(object sender, EventArgs e)
        {
            LoadExpensesFromXml();
            ViewExpensesByDate();
        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadExpensesFromXml();
            RefreshExpenseDisplay();
        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSetBudget_Click(object sender, EventArgs e)
        {
            double budget;

            if (!double.TryParse(txtBudgetAmount.Text, out budget))
            {
                MessageBox.Show("Please enter a valid budget amount.");
                return;
            }

            if (budget < 0)
            {
                MessageBox.Show("Budget cannot be negative.");
                return;
            }

            remainingBudget = budget;
            budgetIsSet = true;

            SaveBudgetToXml();

            txtBudgetAmount.Clear();

            MessageBox.Show("Budget set successfully.");
        }

        private void btnAddBudget_Click(object sender, EventArgs e)
        {
            double addedBudget;

            if (!double.TryParse(txtBudgetAmount.Text, out addedBudget))
            {
                MessageBox.Show("Please enter a valid amount.");
                return;
            }

            if (addedBudget <= 0)
            {
                MessageBox.Show("Amount must be greater than 0.");
                return;
            }

            remainingBudget += addedBudget;
            budgetIsSet = true;

            SaveBudgetToXml();

            txtBudgetAmount.Clear();

            MessageBox.Show("Budget increased successfully.");
        }

        private void btnMonthlyTotal_Click(object sender, EventArgs e)
        {
            LoadExpensesFromXml();

            int selectedMonth = dtpViewDate.Value.Month;
            int selectedYear = dtpViewDate.Value.Year;

            double monthlyTotal = 0;

            foreach (Expense expense in expenses)
            {
                DateTime expenseDate = DateTime.Parse(expense.date);

                if (expenseDate.Month == selectedMonth && expenseDate.Year == selectedYear)
                {
                    monthlyTotal += expense.amount;
                }
            }

            MessageBox.Show("Total for " + dtpViewDate.Value.ToString("MMMM yyyy") + ": ₱" + monthlyTotal);
        }

        private void btnRemoveBudget_Click(object sender, EventArgs e)
        {
            budgetIsSet = false;
            remainingBudget = 0;

            SaveBudgetToXml();

            txtBudgetAmount.Clear();

            MessageBox.Show("Budget removed. Expenses will no longer check the budget.");
        }
    }
}
