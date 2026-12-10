namespace Project3
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.LabelOwner = new System.Windows.Forms.Label();
            this.OwnerName = new System.Windows.Forms.TextBox();
            this.BankAccountGrid = new System.Windows.Forms.DataGridView();
            this.CreateAccount = new System.Windows.Forms.Button();
            this.Deposit = new System.Windows.Forms.Button();
            this.Withdraw = new System.Windows.Forms.Button();
            this.LabelAmount = new System.Windows.Forms.Label();
            this.Amount = new System.Windows.Forms.NumericUpDown();
            this.Delete = new System.Windows.Forms.Button();
            this.DeleteAllAccounts = new System.Windows.Forms.Button();
            this.TextBoxPasswordCheck = new System.Windows.Forms.TextBox();
            this.Login = new System.Windows.Forms.Button();
            this.LabelInterestRate = new System.Windows.Forms.Label();
            this.InterestRate = new System.Windows.Forms.NumericUpDown();
            this.TextBoxPasswordCreate = new System.Windows.Forms.TextBox();
            this.labelPassword = new System.Windows.Forms.Label();
            this.LabelName = new System.Windows.Forms.Label();
            this.TextBoxNameCheck = new System.Windows.Forms.TextBox();
            this.LabelPassword2 = new System.Windows.Forms.Label();
            this.DeleteYourAccount = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.BankAccountGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Amount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.InterestRate)).BeginInit();
            this.SuspendLayout();
            // 
            // LabelOwner
            // 
            this.LabelOwner.AutoSize = true;
            this.LabelOwner.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.LabelOwner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.LabelOwner.Location = new System.Drawing.Point(84, 31);
            this.LabelOwner.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelOwner.Name = "LabelOwner";
            this.LabelOwner.Size = new System.Drawing.Size(120, 37);
            this.LabelOwner.TabIndex = 0;
            this.LabelOwner.Text = "Owner:";
            this.LabelOwner.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // OwnerName
            // 
            this.OwnerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.OwnerName.Location = new System.Drawing.Point(224, 31);
            this.OwnerName.Margin = new System.Windows.Forms.Padding(4);
            this.OwnerName.Name = "OwnerName";
            this.OwnerName.Size = new System.Drawing.Size(416, 44);
            this.OwnerName.TabIndex = 1;
            this.OwnerName.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // BankAccountGrid
            // 
            this.BankAccountGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.BankAccountGrid.BackgroundColor = System.Drawing.Color.CadetBlue;
            this.BankAccountGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.BankAccountGrid.Location = new System.Drawing.Point(669, 31);
            this.BankAccountGrid.Margin = new System.Windows.Forms.Padding(4);
            this.BankAccountGrid.Name = "BankAccountGrid";
            this.BankAccountGrid.RowHeadersWidth = 51;
            this.BankAccountGrid.Size = new System.Drawing.Size(786, 596);
            this.BankAccountGrid.TabIndex = 2;
            this.BankAccountGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // CreateAccount
            // 
            this.CreateAccount.BackColor = System.Drawing.Color.CadetBlue;
            this.CreateAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.CreateAccount.ForeColor = System.Drawing.Color.White;
            this.CreateAccount.Location = new System.Drawing.Point(223, 283);
            this.CreateAccount.Margin = new System.Windows.Forms.Padding(4);
            this.CreateAccount.Name = "CreateAccount";
            this.CreateAccount.Size = new System.Drawing.Size(417, 73);
            this.CreateAccount.TabIndex = 3;
            this.CreateAccount.Text = "CreateAccount";
            this.CreateAccount.UseVisualStyleBackColor = false;
            this.CreateAccount.Click += new System.EventHandler(this.button1_Click);
            // 
            // Deposit
            // 
            this.Deposit.BackColor = System.Drawing.Color.CadetBlue;
            this.Deposit.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.Deposit.ForeColor = System.Drawing.Color.White;
            this.Deposit.Location = new System.Drawing.Point(669, 645);
            this.Deposit.Margin = new System.Windows.Forms.Padding(4);
            this.Deposit.Name = "Deposit";
            this.Deposit.Size = new System.Drawing.Size(371, 73);
            this.Deposit.TabIndex = 4;
            this.Deposit.Text = "Deposit";
            this.Deposit.UseVisualStyleBackColor = false;
            this.Deposit.Click += new System.EventHandler(this.button2_Click);
            // 
            // Withdraw
            // 
            this.Withdraw.BackColor = System.Drawing.Color.CadetBlue;
            this.Withdraw.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.Withdraw.ForeColor = System.Drawing.Color.White;
            this.Withdraw.Location = new System.Drawing.Point(1048, 645);
            this.Withdraw.Margin = new System.Windows.Forms.Padding(4);
            this.Withdraw.Name = "Withdraw";
            this.Withdraw.Size = new System.Drawing.Size(407, 73);
            this.Withdraw.TabIndex = 5;
            this.Withdraw.Text = "Withdraw";
            this.Withdraw.UseVisualStyleBackColor = false;
            this.Withdraw.Click += new System.EventHandler(this.button3_Click);
            // 
            // LabelAmount
            // 
            this.LabelAmount.AutoSize = true;
            this.LabelAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.LabelAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.LabelAmount.Location = new System.Drawing.Point(66, 659);
            this.LabelAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelAmount.Name = "LabelAmount";
            this.LabelAmount.Size = new System.Drawing.Size(138, 37);
            this.LabelAmount.TabIndex = 6;
            this.LabelAmount.Text = "Amount:";
            this.LabelAmount.Click += new System.EventHandler(this.label2_Click);
            // 
            // Amount
            // 
            this.Amount.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.Amount.ForeColor = System.Drawing.Color.DarkCyan;
            this.Amount.Location = new System.Drawing.Point(224, 656);
            this.Amount.Margin = new System.Windows.Forms.Padding(4);
            this.Amount.Name = "Amount";
            this.Amount.Size = new System.Drawing.Size(416, 44);
            this.Amount.TabIndex = 7;
            this.Amount.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // Delete
            // 
            this.Delete.BackColor = System.Drawing.Color.DarkSlateGray;
            this.Delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.Delete.ForeColor = System.Drawing.Color.White;
            this.Delete.Location = new System.Drawing.Point(242, 554);
            this.Delete.Margin = new System.Windows.Forms.Padding(4);
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(166, 73);
            this.Delete.TabIndex = 8;
            this.Delete.Text = "Delete (only admin can)";
            this.Delete.UseVisualStyleBackColor = false;
            this.Delete.Click += new System.EventHandler(this.button4_Click);
            // 
            // DeleteAllAccounts
            // 
            this.DeleteAllAccounts.BackColor = System.Drawing.Color.DarkSlateGray;
            this.DeleteAllAccounts.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.DeleteAllAccounts.ForeColor = System.Drawing.Color.White;
            this.DeleteAllAccounts.Location = new System.Drawing.Point(416, 554);
            this.DeleteAllAccounts.Margin = new System.Windows.Forms.Padding(4);
            this.DeleteAllAccounts.Name = "DeleteAllAccounts";
            this.DeleteAllAccounts.Size = new System.Drawing.Size(224, 73);
            this.DeleteAllAccounts.TabIndex = 9;
            this.DeleteAllAccounts.Text = "Delete all accounts (only admin can)";
            this.DeleteAllAccounts.UseVisualStyleBackColor = false;
            this.DeleteAllAccounts.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // TextBoxPasswordCheck
            // 
            this.TextBoxPasswordCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.TextBoxPasswordCheck.Location = new System.Drawing.Point(224, 485);
            this.TextBoxPasswordCheck.Margin = new System.Windows.Forms.Padding(4);
            this.TextBoxPasswordCheck.Name = "TextBoxPasswordCheck";
            this.TextBoxPasswordCheck.Size = new System.Drawing.Size(335, 44);
            this.TextBoxPasswordCheck.TabIndex = 10;
            // 
            // Login
            // 
            this.Login.BackColor = System.Drawing.Color.DarkSlateGray;
            this.Login.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.Login.ForeColor = System.Drawing.Color.White;
            this.Login.Location = new System.Drawing.Point(567, 485);
            this.Login.Margin = new System.Windows.Forms.Padding(4);
            this.Login.Name = "Login";
            this.Login.Size = new System.Drawing.Size(73, 44);
            this.Login.TabIndex = 12;
            this.Login.Text = "Login";
            this.Login.UseVisualStyleBackColor = false;
            this.Login.Click += new System.EventHandler(this.button5_Click);
            // 
            // LabelInterestRate
            // 
            this.LabelInterestRate.AutoSize = true;
            this.LabelInterestRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.LabelInterestRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.LabelInterestRate.Location = new System.Drawing.Point(84, 195);
            this.LabelInterestRate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelInterestRate.Name = "LabelInterestRate";
            this.LabelInterestRate.Size = new System.Drawing.Size(254, 37);
            this.LabelInterestRate.TabIndex = 13;
            this.LabelInterestRate.Text = "Interest rate (%):";
            this.LabelInterestRate.Click += new System.EventHandler(this.label1_Click_2);
            // 
            // InterestRate
            // 
            this.InterestRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.InterestRate.ForeColor = System.Drawing.Color.DarkCyan;
            this.InterestRate.Location = new System.Drawing.Point(362, 193);
            this.InterestRate.Margin = new System.Windows.Forms.Padding(4);
            this.InterestRate.Name = "InterestRate";
            this.InterestRate.Size = new System.Drawing.Size(278, 44);
            this.InterestRate.TabIndex = 14;
            this.InterestRate.ValueChanged += new System.EventHandler(this.InterestRate_ValueChanged);
            // 
            // TextBoxPasswordCreate
            // 
            this.TextBoxPasswordCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.TextBoxPasswordCreate.Location = new System.Drawing.Point(224, 113);
            this.TextBoxPasswordCreate.Margin = new System.Windows.Forms.Padding(4);
            this.TextBoxPasswordCreate.Name = "TextBoxPasswordCreate";
            this.TextBoxPasswordCreate.Size = new System.Drawing.Size(416, 44);
            this.TextBoxPasswordCreate.TabIndex = 16;
            this.TextBoxPasswordCreate.TextChanged += new System.EventHandler(this.textBox1_TextChanged_1);
            // 
            // labelPassword
            // 
            this.labelPassword.AutoSize = true;
            this.labelPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.labelPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.labelPassword.Location = new System.Drawing.Point(37, 116);
            this.labelPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.Size = new System.Drawing.Size(167, 37);
            this.labelPassword.TabIndex = 15;
            this.labelPassword.Text = "Password:";
            this.labelPassword.Click += new System.EventHandler(this.label1_Click_3);
            // 
            // LabelName
            // 
            this.LabelName.AllowDrop = true;
            this.LabelName.AutoSize = true;
            this.LabelName.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.LabelName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.LabelName.Location = new System.Drawing.Point(92, 434);
            this.LabelName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelName.Name = "LabelName";
            this.LabelName.Size = new System.Drawing.Size(112, 37);
            this.LabelName.TabIndex = 18;
            this.LabelName.Text = "Name:";
            // 
            // TextBoxNameCheck
            // 
            this.TextBoxNameCheck.AllowDrop = true;
            this.TextBoxNameCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.TextBoxNameCheck.Location = new System.Drawing.Point(224, 433);
            this.TextBoxNameCheck.Margin = new System.Windows.Forms.Padding(4);
            this.TextBoxNameCheck.Name = "TextBoxNameCheck";
            this.TextBoxNameCheck.Size = new System.Drawing.Size(335, 44);
            this.TextBoxNameCheck.TabIndex = 17;
            // 
            // LabelPassword2
            // 
            this.LabelPassword2.AutoSize = true;
            this.LabelPassword2.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.LabelPassword2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.LabelPassword2.Location = new System.Drawing.Point(37, 488);
            this.LabelPassword2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelPassword2.Name = "LabelPassword2";
            this.LabelPassword2.Size = new System.Drawing.Size(167, 37);
            this.LabelPassword2.TabIndex = 20;
            this.LabelPassword2.Text = "Password:";
            // 
            // DeleteYourAccount
            // 
            this.DeleteYourAccount.BackColor = System.Drawing.Color.DarkSlateGray;
            this.DeleteYourAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.DeleteYourAccount.ForeColor = System.Drawing.Color.White;
            this.DeleteYourAccount.Location = new System.Drawing.Point(63, 554);
            this.DeleteYourAccount.Margin = new System.Windows.Forms.Padding(4);
            this.DeleteYourAccount.Name = "DeleteYourAccount";
            this.DeleteYourAccount.Size = new System.Drawing.Size(171, 73);
            this.DeleteYourAccount.TabIndex = 21;
            this.DeleteYourAccount.Text = "Delete Your account";
            this.DeleteYourAccount.UseVisualStyleBackColor = false;
            this.DeleteYourAccount.Click += new System.EventHandler(this.DeleteYourAccount_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.DarkCyan;
            this.ClientSize = new System.Drawing.Size(1466, 731);
            this.Controls.Add(this.DeleteYourAccount);
            this.Controls.Add(this.LabelPassword2);
            this.Controls.Add(this.LabelName);
            this.Controls.Add(this.TextBoxNameCheck);
            this.Controls.Add(this.TextBoxPasswordCreate);
            this.Controls.Add(this.labelPassword);
            this.Controls.Add(this.InterestRate);
            this.Controls.Add(this.LabelInterestRate);
            this.Controls.Add(this.Login);
            this.Controls.Add(this.TextBoxPasswordCheck);
            this.Controls.Add(this.DeleteAllAccounts);
            this.Controls.Add(this.Delete);
            this.Controls.Add(this.Amount);
            this.Controls.Add(this.LabelAmount);
            this.Controls.Add(this.Withdraw);
            this.Controls.Add(this.Deposit);
            this.Controls.Add(this.CreateAccount);
            this.Controls.Add(this.BankAccountGrid);
            this.Controls.Add(this.OwnerName);
            this.Controls.Add(this.LabelOwner);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.BankAccountGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Amount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.InterestRate)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LabelOwner;
        private System.Windows.Forms.TextBox OwnerName;
        private System.Windows.Forms.DataGridView BankAccountGrid;
        private System.Windows.Forms.Button CreateAccount;
        private System.Windows.Forms.Button Deposit;
        private System.Windows.Forms.Button Withdraw;
        private System.Windows.Forms.Label LabelAmount;
        private System.Windows.Forms.NumericUpDown Amount;
        private System.Windows.Forms.Button Delete;
        private System.Windows.Forms.Button DeleteAllAccounts;
        private System.Windows.Forms.TextBox TextBoxPasswordCheck;
        private System.Windows.Forms.Button Login;
        private System.Windows.Forms.Label LabelInterestRate;
        private System.Windows.Forms.NumericUpDown InterestRate;
        private System.Windows.Forms.TextBox TextBoxPasswordCreate;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.Label LabelName;
        private System.Windows.Forms.TextBox TextBoxNameCheck;
        private System.Windows.Forms.Label LabelPassword2;
        private System.Windows.Forms.Button DeleteYourAccount;
    }
}

