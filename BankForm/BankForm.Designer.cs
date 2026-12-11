namespace BankManager
{
    partial class BankForm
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
            this.grpAccount = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblFamilyName = new System.Windows.Forms.Label();
            this.txtFamilyName = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblNewMyPassword = new System.Windows.Forms.Label();
            this.txtNewMyPassword = new System.Windows.Forms.TextBox();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.lblCurrentUser = new System.Windows.Forms.Label();
            this.grpMoney = new System.Windows.Forms.GroupBox();
            this.btnOpenAccount = new System.Windows.Forms.Button();
            this.lblInterestRate = new System.Windows.Forms.Label();
            this.numInterestRate = new System.Windows.Forms.NumericUpDown();
            this.btnOpenSavings = new System.Windows.Forms.Button();
            this.lblAmount = new System.Windows.Forms.Label();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.btnDeposit = new System.Windows.Forms.Button();
            this.btnWithdraw = new System.Windows.Forms.Button();
            this.btnDeleteMyAccount = new System.Windows.Forms.Button();
            this.btnDeleteMe = new System.Windows.Forms.Button();
            this.grpAdmin = new System.Windows.Forms.GroupBox();
            this.lblTargetUsername = new System.Windows.Forms.Label();
            this.txtTargetUsername = new System.Windows.Forms.TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.btnDeleteAccount = new System.Windows.Forms.Button();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.btnCreateAdmin = new System.Windows.Forms.Button();
            this.dgvAccounts = new System.Windows.Forms.DataGridView();
            this.grpAccount.SuspendLayout();
            this.grpMoney.SuspendLayout();
            this.grpAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterestRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).BeginInit();
            this.SuspendLayout();
            // 
            // grpAccount
            // 
            this.grpAccount.Controls.Add(this.lblName);
            this.grpAccount.Controls.Add(this.txtName);
            this.grpAccount.Controls.Add(this.lblFamilyName);
            this.grpAccount.Controls.Add(this.txtFamilyName);
            this.grpAccount.Controls.Add(this.lblUsername);
            this.grpAccount.Controls.Add(this.txtUsername);
            this.grpAccount.Controls.Add(this.lblPassword);
            this.grpAccount.Controls.Add(this.txtPassword);
            this.grpAccount.Controls.Add(this.btnRegister);
            this.grpAccount.Controls.Add(this.btnLogin);
            this.grpAccount.Controls.Add(this.btnLogout);
            this.grpAccount.Controls.Add(this.lblNewMyPassword);
            this.grpAccount.Controls.Add(this.txtNewMyPassword);
            this.grpAccount.Controls.Add(this.btnChangePassword);
            this.grpAccount.Controls.Add(this.lblCurrentUser);
            this.grpAccount.ForeColor = System.Drawing.Color.White;
            this.grpAccount.Location = new System.Drawing.Point(12, 12);
            this.grpAccount.Name = "grpAccount";
            this.grpAccount.Size = new System.Drawing.Size(330, 300);
            this.grpAccount.TabIndex = 0;
            this.grpAccount.Text = "Account";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 30);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Name:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(130, 27);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(180, 22);
            this.txtName.TabIndex = 2;
            // 
            // lblFamilyName
            // 
            this.lblFamilyName.AutoSize = true;
            this.lblFamilyName.Location = new System.Drawing.Point(12, 62);
            this.lblFamilyName.Name = "lblFamilyName";
            this.lblFamilyName.TabIndex = 3;
            this.lblFamilyName.Text = "Family name:";
            // 
            // txtFamilyName
            // 
            this.txtFamilyName.Location = new System.Drawing.Point(130, 59);
            this.txtFamilyName.Name = "txtFamilyName";
            this.txtFamilyName.Size = new System.Drawing.Size(180, 22);
            this.txtFamilyName.TabIndex = 4;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(12, 94);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.TabIndex = 5;
            this.lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(130, 91);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(180, 22);
            this.txtUsername.TabIndex = 6;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(12, 126);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TabIndex = 7;
            this.lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(130, 123);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(180, 22);
            this.txtPassword.TabIndex = 8;
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(12, 160);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(100, 30);
            this.btnRegister.TabIndex = 9;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(118, 160);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(100, 30);
            this.btnLogin.TabIndex = 10;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(224, 160);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(90, 30);
            this.btnLogout.TabIndex = 11;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblNewMyPassword
            // 
            this.lblNewMyPassword.AutoSize = true;
            this.lblNewMyPassword.Location = new System.Drawing.Point(12, 206);
            this.lblNewMyPassword.Name = "lblNewMyPassword";
            this.lblNewMyPassword.TabIndex = 12;
            this.lblNewMyPassword.Text = "New password:";
            // 
            // txtNewMyPassword
            // 
            this.txtNewMyPassword.Location = new System.Drawing.Point(130, 203);
            this.txtNewMyPassword.Name = "txtNewMyPassword";
            this.txtNewMyPassword.PasswordChar = '*';
            this.txtNewMyPassword.Size = new System.Drawing.Size(180, 22);
            this.txtNewMyPassword.TabIndex = 13;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(12, 235);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(302, 30);
            this.btnChangePassword.TabIndex = 14;
            this.btnChangePassword.Text = "Change my password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // lblCurrentUser
            // 
            this.lblCurrentUser.AutoSize = true;
            this.lblCurrentUser.Location = new System.Drawing.Point(12, 274);
            this.lblCurrentUser.Name = "lblCurrentUser";
            this.lblCurrentUser.TabIndex = 15;
            this.lblCurrentUser.Text = "Not logged in";
            // 
            // grpMoney
            // 
            this.grpMoney.Controls.Add(this.btnOpenAccount);
            this.grpMoney.Controls.Add(this.lblInterestRate);
            this.grpMoney.Controls.Add(this.numInterestRate);
            this.grpMoney.Controls.Add(this.btnOpenSavings);
            this.grpMoney.Controls.Add(this.lblAmount);
            this.grpMoney.Controls.Add(this.numAmount);
            this.grpMoney.Controls.Add(this.btnDeposit);
            this.grpMoney.Controls.Add(this.btnWithdraw);
            this.grpMoney.Controls.Add(this.btnDeleteMyAccount);
            this.grpMoney.Controls.Add(this.btnDeleteMe);
            this.grpMoney.ForeColor = System.Drawing.Color.White;
            this.grpMoney.Location = new System.Drawing.Point(12, 320);
            this.grpMoney.Name = "grpMoney";
            this.grpMoney.Size = new System.Drawing.Size(330, 330);
            this.grpMoney.TabIndex = 16;
            this.grpMoney.Text = "Money";
            // 
            // btnOpenAccount
            // 
            this.btnOpenAccount.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnOpenAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenAccount.ForeColor = System.Drawing.Color.White;
            this.btnOpenAccount.Location = new System.Drawing.Point(12, 28);
            this.btnOpenAccount.Name = "btnOpenAccount";
            this.btnOpenAccount.Size = new System.Drawing.Size(302, 30);
            this.btnOpenAccount.TabIndex = 17;
            this.btnOpenAccount.Text = "Open regular account";
            this.btnOpenAccount.UseVisualStyleBackColor = false;
            this.btnOpenAccount.Click += new System.EventHandler(this.btnOpenAccount_Click);
            // 
            // lblInterestRate
            // 
            this.lblInterestRate.AutoSize = true;
            this.lblInterestRate.Location = new System.Drawing.Point(12, 74);
            this.lblInterestRate.Name = "lblInterestRate";
            this.lblInterestRate.TabIndex = 18;
            this.lblInterestRate.Text = "Interest rate (%):";
            // 
            // numInterestRate
            // 
            this.numInterestRate.Location = new System.Drawing.Point(150, 72);
            this.numInterestRate.Name = "numInterestRate";
            this.numInterestRate.DecimalPlaces = 2;
            this.numInterestRate.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numInterestRate.Size = new System.Drawing.Size(120, 22);
            this.numInterestRate.TabIndex = 19;
            // 
            // btnOpenSavings
            // 
            this.btnOpenSavings.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnOpenSavings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenSavings.ForeColor = System.Drawing.Color.White;
            this.btnOpenSavings.Location = new System.Drawing.Point(12, 104);
            this.btnOpenSavings.Name = "btnOpenSavings";
            this.btnOpenSavings.Size = new System.Drawing.Size(302, 30);
            this.btnOpenSavings.TabIndex = 20;
            this.btnOpenSavings.Text = "Open savings account";
            this.btnOpenSavings.UseVisualStyleBackColor = false;
            this.btnOpenSavings.Click += new System.EventHandler(this.btnOpenSavings_Click);
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(12, 152);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.TabIndex = 21;
            this.lblAmount.Text = "Amount:";
            // 
            // numAmount
            // 
            this.numAmount.Location = new System.Drawing.Point(150, 150);
            this.numAmount.Name = "numAmount";
            this.numAmount.DecimalPlaces = 2;
            this.numAmount.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            this.numAmount.Size = new System.Drawing.Size(120, 22);
            this.numAmount.TabIndex = 22;
            // 
            // btnDeposit
            // 
            this.btnDeposit.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnDeposit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeposit.ForeColor = System.Drawing.Color.White;
            this.btnDeposit.Location = new System.Drawing.Point(12, 182);
            this.btnDeposit.Name = "btnDeposit";
            this.btnDeposit.Size = new System.Drawing.Size(148, 30);
            this.btnDeposit.TabIndex = 23;
            this.btnDeposit.Text = "Deposit";
            this.btnDeposit.UseVisualStyleBackColor = false;
            this.btnDeposit.Click += new System.EventHandler(this.btnDeposit_Click);
            // 
            // btnWithdraw
            // 
            this.btnWithdraw.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnWithdraw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWithdraw.ForeColor = System.Drawing.Color.White;
            this.btnWithdraw.Location = new System.Drawing.Point(166, 182);
            this.btnWithdraw.Name = "btnWithdraw";
            this.btnWithdraw.Size = new System.Drawing.Size(148, 30);
            this.btnWithdraw.TabIndex = 24;
            this.btnWithdraw.Text = "Withdraw";
            this.btnWithdraw.UseVisualStyleBackColor = false;
            this.btnWithdraw.Click += new System.EventHandler(this.btnWithdraw_Click);
            // 
            // btnDeleteMyAccount
            // 
            this.btnDeleteMyAccount.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnDeleteMyAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteMyAccount.ForeColor = System.Drawing.Color.White;
            this.btnDeleteMyAccount.Location = new System.Drawing.Point(12, 236);
            this.btnDeleteMyAccount.Name = "btnDeleteMyAccount";
            this.btnDeleteMyAccount.Size = new System.Drawing.Size(302, 30);
            this.btnDeleteMyAccount.TabIndex = 25;
            this.btnDeleteMyAccount.Text = "Close my account";
            this.btnDeleteMyAccount.UseVisualStyleBackColor = false;
            this.btnDeleteMyAccount.Click += new System.EventHandler(this.btnDeleteMyAccount_Click);
            // 
            // btnDeleteMe
            // 
            this.btnDeleteMe.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnDeleteMe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteMe.ForeColor = System.Drawing.Color.White;
            this.btnDeleteMe.Location = new System.Drawing.Point(12, 272);
            this.btnDeleteMe.Name = "btnDeleteMe";
            this.btnDeleteMe.Size = new System.Drawing.Size(302, 30);
            this.btnDeleteMe.TabIndex = 26;
            this.btnDeleteMe.Text = "Delete my user and account";
            this.btnDeleteMe.UseVisualStyleBackColor = false;
            this.btnDeleteMe.Click += new System.EventHandler(this.btnDeleteMe_Click);
            // 
            // grpAdmin
            // 
            this.grpAdmin.Controls.Add(this.lblTargetUsername);
            this.grpAdmin.Controls.Add(this.txtTargetUsername);
            this.grpAdmin.Controls.Add(this.lblNewPassword);
            this.grpAdmin.Controls.Add(this.txtNewPassword);
            this.grpAdmin.Controls.Add(this.btnResetPassword);
            this.grpAdmin.Controls.Add(this.btnDeleteAccount);
            this.grpAdmin.Controls.Add(this.btnDeleteUser);
            this.grpAdmin.Controls.Add(this.btnCreateAdmin);
            this.grpAdmin.ForeColor = System.Drawing.Color.White;
            this.grpAdmin.Location = new System.Drawing.Point(354, 12);
            this.grpAdmin.Name = "grpAdmin";
            this.grpAdmin.Size = new System.Drawing.Size(700, 130);
            this.grpAdmin.TabIndex = 27;
            this.grpAdmin.Text = "Admin";
            // 
            // lblTargetUsername
            // 
            this.lblTargetUsername.AutoSize = true;
            this.lblTargetUsername.Location = new System.Drawing.Point(12, 30);
            this.lblTargetUsername.Name = "lblTargetUsername";
            this.lblTargetUsername.TabIndex = 28;
            this.lblTargetUsername.Text = "Username:";
            // 
            // txtTargetUsername
            // 
            this.txtTargetUsername.Location = new System.Drawing.Point(130, 27);
            this.txtTargetUsername.Name = "txtTargetUsername";
            this.txtTargetUsername.Size = new System.Drawing.Size(180, 22);
            this.txtTargetUsername.TabIndex = 29;
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Location = new System.Drawing.Point(330, 30);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.TabIndex = 30;
            this.lblNewPassword.Text = "New password:";
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Location = new System.Drawing.Point(450, 27);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '*';
            this.txtNewPassword.Size = new System.Drawing.Size(180, 22);
            this.txtNewPassword.TabIndex = 31;
            // 
            // btnResetPassword
            // 
            this.btnResetPassword.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnResetPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetPassword.ForeColor = System.Drawing.Color.White;
            this.btnResetPassword.Location = new System.Drawing.Point(12, 70);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(160, 30);
            this.btnResetPassword.TabIndex = 32;
            this.btnResetPassword.Text = "Reset password";
            this.btnResetPassword.UseVisualStyleBackColor = false;
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);
            // 
            // btnDeleteAccount
            // 
            this.btnDeleteAccount.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnDeleteAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteAccount.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAccount.Location = new System.Drawing.Point(178, 70);
            this.btnDeleteAccount.Name = "btnDeleteAccount";
            this.btnDeleteAccount.Size = new System.Drawing.Size(160, 30);
            this.btnDeleteAccount.TabIndex = 33;
            this.btnDeleteAccount.Text = "Close account";
            this.btnDeleteAccount.UseVisualStyleBackColor = false;
            this.btnDeleteAccount.Click += new System.EventHandler(this.btnDeleteAccount_Click);
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnDeleteUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteUser.ForeColor = System.Drawing.Color.White;
            this.btnDeleteUser.Location = new System.Drawing.Point(344, 70);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(160, 30);
            this.btnDeleteUser.TabIndex = 34;
            this.btnDeleteUser.Text = "Delete user";
            this.btnDeleteUser.UseVisualStyleBackColor = false;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            // 
            // btnCreateAdmin
            // 
            this.btnCreateAdmin.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnCreateAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateAdmin.ForeColor = System.Drawing.Color.White;
            this.btnCreateAdmin.Location = new System.Drawing.Point(510, 70);
            this.btnCreateAdmin.Name = "btnCreateAdmin";
            this.btnCreateAdmin.Size = new System.Drawing.Size(176, 30);
            this.btnCreateAdmin.TabIndex = 35;
            this.btnCreateAdmin.Text = "Create admin";
            this.btnCreateAdmin.UseVisualStyleBackColor = false;
            this.btnCreateAdmin.Click += new System.EventHandler(this.btnCreateAdmin_Click);
            // 
            // dgvAccounts
            // 
            this.dgvAccounts.Location = new System.Drawing.Point(354, 154);
            this.dgvAccounts.Name = "dgvAccounts";
            this.dgvAccounts.AllowUserToAddRows = false;
            this.dgvAccounts.AllowUserToDeleteRows = false;
            this.dgvAccounts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAccounts.ReadOnly = true;
            this.dgvAccounts.RowHeadersVisible = false;
            this.dgvAccounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAccounts.Size = new System.Drawing.Size(700, 496);
            this.dgvAccounts.TabIndex = 36;
            // 
            // BankForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkCyan;
            this.ClientSize = new System.Drawing.Size(1066, 662);
            this.Controls.Add(this.grpAccount);
            this.Controls.Add(this.grpMoney);
            this.Controls.Add(this.grpAdmin);
            this.Controls.Add(this.dgvAccounts);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "BankForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bank Manager";
            this.grpAccount.ResumeLayout(false);
            this.grpAccount.PerformLayout();
            this.grpMoney.ResumeLayout(false);
            this.grpMoney.PerformLayout();
            this.grpAdmin.ResumeLayout(false);
            this.grpAdmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterestRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpAccount;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblFamilyName;
        private System.Windows.Forms.TextBox txtFamilyName;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblNewMyPassword;
        private System.Windows.Forms.TextBox txtNewMyPassword;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.GroupBox grpMoney;
        private System.Windows.Forms.Button btnOpenAccount;
        private System.Windows.Forms.Label lblInterestRate;
        private System.Windows.Forms.NumericUpDown numInterestRate;
        private System.Windows.Forms.Button btnOpenSavings;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.Button btnDeposit;
        private System.Windows.Forms.Button btnWithdraw;
        private System.Windows.Forms.Button btnDeleteMyAccount;
        private System.Windows.Forms.Button btnDeleteMe;
        private System.Windows.Forms.GroupBox grpAdmin;
        private System.Windows.Forms.Label lblTargetUsername;
        private System.Windows.Forms.TextBox txtTargetUsername;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Button btnDeleteAccount;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.Button btnCreateAdmin;
        private System.Windows.Forms.DataGridView dgvAccounts;
    }
}
