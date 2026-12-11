using System;
using System.Windows.Forms;

namespace Project3
{
    public partial class BankForm : Form
    {
        private readonly Bank _bank = new Bank("Bank Manager");

        public BankForm()
        {
            InitializeComponent();

            RefreshView();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // TODO: call _bank.RegisterCustomer(txtName.Text, txtFamilyName.Text, txtUsername.Text, txtPassword.Text), then ShowInfo(...) via Run(...)
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // TODO: call _bank.Login(txtUsername.Text, txtPassword.Text); if it returns false -> ShowError("Wrong username or password"), then txtPassword.Clear() via Run(...)
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // TODO: call _bank.Logout() via Run(...)
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            // TODO: call _bank.ChangePassword(txtPassword.Text, txtNewMyPassword.Text), then clear both fields via Run(...)
        }

        private void btnOpenAccount_Click(object sender, EventArgs e)
        {
            // TODO: call _bank.OpenAccount() via Run(...)
        }

        private void btnOpenSavings_Click(object sender, EventArgs e)
        {
            // TODO: call _bank.OpenSavingsAccount(numInterestRate.Value) via Run(...)
        }

        // Example: every button calls one Bank method inside Run(...)
        private void btnDeposit_Click(object sender, EventArgs e)
        {
            Run(() => _bank.Deposit(numAmount.Value));
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            // TODO: call _bank.Withdraw(numAmount.Value) via Run(...)
        }

        private void btnDeleteMyAccount_Click(object sender, EventArgs e)
        {
            // TODO: call if (Confirm(...)) -> _bank.DeleteCurrentAccount() via Run(...)
        }

        private void btnDeleteMe_Click(object sender, EventArgs e)
        {
            // TODO: call if (Confirm(...)) -> _bank.DeleteCurrentAccountAndUser() via Run(...)
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            // TODO: call _bank.ResetPassword(txtTargetUsername.Text, txtNewPassword.Text) via Run(...)
        }

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            // TODO: call if (Confirm(...)) -> _bank.DeleteAccount(txtTargetUsername.Text) via Run(...)
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            // TODO: call if (Confirm(...)) -> _bank.DeleteAccountAndUser(txtTargetUsername.Text) via Run(...)
        }

        private void btnCreateAdmin_Click(object sender, EventArgs e)
        {
            // TODO: call _bank.CreateAdmin(txtName.Text, txtFamilyName.Text, txtTargetUsername.Text, txtNewPassword.Text) via Run(...)
        }

        // Runs a bank operation, shows its error if it fails and updates the screen anyway
        private void Run(Action operation)
        {
            try
            {
                operation();
            }
            catch (Exception ex) when (ex is BankException || ex is ArgumentException || ex is InvalidOperationException)
            {
                // ArgumentException adds "Parameter name: ..." on a second line, the user does not need it
                ShowError(ex.Message.Split(new[] { Environment.NewLine }, StringSplitOptions.None)[0]);
            }

            RefreshView();
        }

        private void RefreshView()
        {
            bool loggedIn = _bank.CurrentUser != null;

            lblCurrentUser.Text = loggedIn
                ? $"Logged in as {_bank.CurrentUser}" + (_bank.IsAdmin ? " (admin)" : "")
                : "Not logged in";

            grpMoney.Enabled = loggedIn;
            grpAdmin.Visible = _bank.IsAdmin;
            btnLogout.Enabled = loggedIn;
            btnChangePassword.Enabled = loggedIn;

            dgvAccounts.DataSource = loggedIn ? _bank.GetVisibleAccounts() : null;
        }

        private static bool Confirm(string question)
        {
            return MessageBox.Show(question, "Are you sure?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private static void ShowInfo(string text)
        {
            MessageBox.Show(text, "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void ShowError(string text)
        {
            MessageBox.Show(text, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
