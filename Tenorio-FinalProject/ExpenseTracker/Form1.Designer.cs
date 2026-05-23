namespace ExpenseTracker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblExpenseName = new Label();
            txtExpenseName = new TextBox();
            lblAmount = new Label();
            txtAmount = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblExpenseDate = new Label();
            dtpExpenseDate = new DateTimePicker();
            lstExpenses = new ListBox();
            lblTotal = new Label();
            btnAddExpense = new Button();
            btnDeleteExpense = new Button();
            btnLoadExpenses = new Button();
            dtpViewDate = new DateTimePicker();
            lblViewDate = new Label();
            btnViewAll = new Button();
            lblBudgetInput = new Label();
            lblNotes = new Label();
            lbloptionals = new Label();
            txtNotes = new TextBox();
            txtBudgetAmount = new TextBox();
            btnSetBudget = new Button();
            btnAddBudget = new Button();
            lblBudgetRemaining = new Label();
            btnMonthlyTotal = new Button();
            btnRemoveBudget = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(570, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(152, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Daily Expense Tracker";
            // 
            // lblExpenseName
            // 
            lblExpenseName.AutoSize = true;
            lblExpenseName.Location = new Point(23, 25);
            lblExpenseName.Name = "lblExpenseName";
            lblExpenseName.Size = new Size(107, 20);
            lblExpenseName.TabIndex = 1;
            lblExpenseName.Text = "Expense Name";
            // 
            // txtExpenseName
            // 
            txtExpenseName.Location = new Point(23, 48);
            txtExpenseName.Name = "txtExpenseName";
            txtExpenseName.Size = new Size(125, 27);
            txtExpenseName.TabIndex = 2;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(193, 25);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(62, 20);
            lblAmount.TabIndex = 3;
            lblAmount.Text = "Amount";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(193, 48);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(125, 27);
            txtAmount.TabIndex = 4;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(356, 25);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(69, 20);
            lblCategory.TabIndex = 5;
            lblCategory.Text = "Category";
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(356, 48);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(151, 28);
            cboCategory.TabIndex = 6;
            cboCategory.SelectedIndexChanged += cboCategory_SelectedIndexChanged;
            // 
            // lblExpenseDate
            // 
            lblExpenseDate.AutoSize = true;
            lblExpenseDate.Location = new Point(19, 99);
            lblExpenseDate.Name = "lblExpenseDate";
            lblExpenseDate.Size = new Size(99, 20);
            lblExpenseDate.TabIndex = 7;
            lblExpenseDate.Text = "Expense Date";
            lblExpenseDate.Click += lblDate_Click;
            // 
            // dtpExpenseDate
            // 
            dtpExpenseDate.Location = new Point(19, 122);
            dtpExpenseDate.Name = "dtpExpenseDate";
            dtpExpenseDate.Size = new Size(250, 27);
            dtpExpenseDate.TabIndex = 8;
            // 
            // lstExpenses
            // 
            lstExpenses.FormattingEnabled = true;
            lstExpenses.Location = new Point(600, 232);
            lstExpenses.Name = "lstExpenses";
            lstExpenses.Size = new Size(664, 264);
            lstExpenses.TabIndex = 9;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(600, 499);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(66, 20);
            lblTotal.TabIndex = 10;
            lblTotal.Text = "Total: ₱0";
            // 
            // btnAddExpense
            // 
            btnAddExpense.Location = new Point(16, 407);
            btnAddExpense.Name = "btnAddExpense";
            btnAddExpense.Size = new Size(111, 29);
            btnAddExpense.TabIndex = 11;
            btnAddExpense.Text = "Add Expense";
            btnAddExpense.UseVisualStyleBackColor = true;
            btnAddExpense.Click += btnAddExpense_Click;
            // 
            // btnDeleteExpense
            // 
            btnDeleteExpense.Location = new Point(1135, 196);
            btnDeleteExpense.Name = "btnDeleteExpense";
            btnDeleteExpense.Size = new Size(129, 31);
            btnDeleteExpense.TabIndex = 12;
            btnDeleteExpense.Text = "Delete Selected";
            btnDeleteExpense.UseVisualStyleBackColor = true;
            btnDeleteExpense.Click += btnDeleteExpense_Click;
            // 
            // btnLoadExpenses
            // 
            btnLoadExpenses.Location = new Point(600, 197);
            btnLoadExpenses.Name = "btnLoadExpenses";
            btnLoadExpenses.Size = new Size(122, 29);
            btnLoadExpenses.TabIndex = 13;
            btnLoadExpenses.Text = "View Expenses";
            btnLoadExpenses.UseVisualStyleBackColor = true;
            btnLoadExpenses.Click += btnLoadExpenses_Click;
            // 
            // dtpViewDate
            // 
            dtpViewDate.Location = new Point(600, 143);
            dtpViewDate.Name = "dtpViewDate";
            dtpViewDate.Size = new Size(250, 27);
            dtpViewDate.TabIndex = 14;
            // 
            // lblViewDate
            // 
            lblViewDate.AutoSize = true;
            lblViewDate.Location = new Point(600, 120);
            lblViewDate.Name = "lblViewDate";
            lblViewDate.Size = new Size(77, 20);
            lblViewDate.TabIndex = 15;
            lblViewDate.Text = "View Date";
            // 
            // btnViewAll
            // 
            btnViewAll.Location = new Point(737, 197);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(94, 29);
            btnViewAll.TabIndex = 16;
            btnViewAll.Text = "View All";
            btnViewAll.UseVisualStyleBackColor = true;
            btnViewAll.Click += btnViewAll_Click;
            // 
            // lblBudgetInput
            // 
            lblBudgetInput.AutoSize = true;
            lblBudgetInput.Location = new Point(16, 246);
            lblBudgetInput.Name = "lblBudgetInput";
            lblBudgetInput.Size = new Size(114, 20);
            lblBudgetInput.TabIndex = 17;
            lblBudgetInput.Text = "Budget Amount";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(207, 246);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(48, 20);
            lblNotes.TabIndex = 18;
            lblNotes.Text = "Notes";
            // 
            // lbloptionals
            // 
            lbloptionals.AutoSize = true;
            lbloptionals.Location = new Point(16, 194);
            lbloptionals.Name = "lbloptionals";
            lbloptionals.Size = new Size(76, 20);
            lbloptionals.TabIndex = 19;
            lbloptionals.Text = "Optionals:";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(207, 269);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(349, 27);
            txtNotes.TabIndex = 20;
            // 
            // txtBudgetAmount
            // 
            txtBudgetAmount.Location = new Point(19, 269);
            txtBudgetAmount.Name = "txtBudgetAmount";
            txtBudgetAmount.Size = new Size(125, 27);
            txtBudgetAmount.TabIndex = 21;
            // 
            // btnSetBudget
            // 
            btnSetBudget.Location = new Point(19, 302);
            btnSetBudget.Name = "btnSetBudget";
            btnSetBudget.Size = new Size(94, 29);
            btnSetBudget.TabIndex = 22;
            btnSetBudget.Text = "Set Budget";
            btnSetBudget.UseVisualStyleBackColor = true;
            btnSetBudget.Click += btnSetBudget_Click;
            // 
            // btnAddBudget
            // 
            btnAddBudget.Location = new Point(16, 343);
            btnAddBudget.Name = "btnAddBudget";
            btnAddBudget.Size = new Size(113, 29);
            btnAddBudget.TabIndex = 23;
            btnAddBudget.Text = "Add Budget";
            btnAddBudget.UseVisualStyleBackColor = true;
            btnAddBudget.Click += btnAddBudget_Click;
            // 
            // lblBudgetRemaining
            // 
            lblBudgetRemaining.AutoSize = true;
            lblBudgetRemaining.Location = new Point(207, 352);
            lblBudgetRemaining.Name = "lblBudgetRemaining";
            lblBudgetRemaining.Size = new Size(156, 20);
            lblBudgetRemaining.TabIndex = 24;
            lblBudgetRemaining.Text = "Remaining Budget: ₱0";
            // 
            // btnMonthlyTotal
            // 
            btnMonthlyTotal.Location = new Point(851, 196);
            btnMonthlyTotal.Name = "btnMonthlyTotal";
            btnMonthlyTotal.Size = new Size(131, 29);
            btnMonthlyTotal.TabIndex = 25;
            btnMonthlyTotal.Text = "Monthly Total";
            btnMonthlyTotal.UseVisualStyleBackColor = true;
            btnMonthlyTotal.Click += btnMonthlyTotal_Click;
            // 
            // btnRemoveBudget
            // 
            btnRemoveBudget.Location = new Point(207, 375);
            btnRemoveBudget.Name = "btnRemoveBudget";
            btnRemoveBudget.Size = new Size(131, 29);
            btnRemoveBudget.TabIndex = 26;
            btnRemoveBudget.Text = "Remove Budget";
            btnRemoveBudget.UseVisualStyleBackColor = true;
            btnRemoveBudget.Click += btnRemoveBudget_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1334, 562);
            Controls.Add(btnRemoveBudget);
            Controls.Add(btnMonthlyTotal);
            Controls.Add(lblBudgetRemaining);
            Controls.Add(btnAddBudget);
            Controls.Add(btnSetBudget);
            Controls.Add(txtBudgetAmount);
            Controls.Add(txtNotes);
            Controls.Add(lbloptionals);
            Controls.Add(lblNotes);
            Controls.Add(lblBudgetInput);
            Controls.Add(btnViewAll);
            Controls.Add(lblViewDate);
            Controls.Add(dtpViewDate);
            Controls.Add(btnLoadExpenses);
            Controls.Add(btnDeleteExpense);
            Controls.Add(btnAddExpense);
            Controls.Add(lblTotal);
            Controls.Add(lstExpenses);
            Controls.Add(dtpExpenseDate);
            Controls.Add(lblExpenseDate);
            Controls.Add(cboCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtAmount);
            Controls.Add(lblAmount);
            Controls.Add(txtExpenseName);
            Controls.Add(lblExpenseName);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "Daily Expense Tracker";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblExpenseName;
        private TextBox txtExpenseName;
        private Label lblAmount;
        private TextBox txtAmount;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private ListBox lstExpenses;
        private Label lblTotal;
        private Button btnAddExpense;
        private Button btnDeleteExpense;
        private Button btnLoadExpenses;
        private Label lblExpenseDate;
        private DateTimePicker dtpExpenseDate;
        private DateTimePicker dtpViewDate;
        private Label lblViewDate;
        private Button btnViewAll;
        private Label lblBudgetInput;
        private Label lblNotes;
        private Label lbloptionals;
        private TextBox txtNotes;
        private TextBox txtBudgetAmount;
        private Button btnSetBudget;
        private Button btnAddBudget;
        private Label lblBudgetRemaining;
        private Button btnMonthlyTotal;
        private Button btnRemoveBudget;
    }
}
