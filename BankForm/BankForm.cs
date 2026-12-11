using System;
using System.IO;
using System.Windows.Forms;

namespace BankManager
{
    public partial class BankForm : Form
    {
        private readonly Bank _bank;

        // The bank is loaded in Program before the form opens
        internal BankForm(Bank bank)
        {
            if (bank == null)
                throw new ArgumentNullException(nameof(bank));

            InitializeComponent();

            _bank = bank;

            RefreshView();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                Role role = _bank.RegisterCustomer(txtName.Text, txtFamilyName.Text, txtUsername.Text, txtPassword.Text);

                if (role == Role.Admin)
                    ShowInfo("Registration as admin completed. You can log in now");
                else
                    ShowInfo("Registration completed. You can log in now");

                txtName.Clear();
                txtFamilyName.Clear();
                txtPassword.Clear();
            });
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                if (_bank.Login(txtUsername.Text, txtPassword.Text))
                    ShowInfo("Login completed. You can use the app now");
                else
                    ShowError("Login failed. Wrong username or password");

                txtPassword.Clear();
            });
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Run(() => _bank.Logout());
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                _bank.ChangePassword(txtPassword.Text, txtNewMyPassword.Text);

                ShowInfo("Password changed. You can log in with the new password now");

                txtPassword.Clear();
                txtNewMyPassword.Clear();
            });
        }

        private void btnOpenAccount_Click(object sender, EventArgs e)
        {
            Run(() => _bank.OpenAccount());
        }

        private void btnOpenSavings_Click(object sender, EventArgs e)
        {
            Run(() => _bank.OpenSavingsAccount(numInterestRate.Value));
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            Run(() => _bank.Deposit(numAmount.Value));
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            Run(() => _bank.Withdraw(numAmount.Value));
        }

        private void btnDeleteMyAccount_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                if (Confirm("Are you sure you want to close your account? Your balance will be lost. This cannot be undone"))
                    _bank.DeleteCurrentAccount();
            });
        }

        private void btnDeleteMe_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                if (Confirm("Are you sure you want to delete yourself from the system? Your user and your account will be lost. This cannot be undone"))
                    _bank.DeleteCurrentAccountAndUser();
            });
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                _bank.ResetPassword(txtTargetUsername.Text, txtNewPassword.Text);

                ShowInfo($"Password of '{txtTargetUsername.Text}' is reset");

                txtTargetUsername.Clear();
                txtNewPassword.Clear();
            });
        }

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                if (Confirm("Are you sure you want to close this account? The balance of this account will be lost. This cannot be undone"))
                {
                    _bank.DeleteAccount(txtTargetUsername.Text);

                    txtTargetUsername.Clear();
                }
            });
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                if (Confirm("Are you sure you want to delete this user from the system? The user and the account will be lost. This cannot be undone"))
                {
                    _bank.DeleteAccountAndUser(txtTargetUsername.Text);

                    txtTargetUsername.Clear();
                }
            });
        }

        private void btnCreateAdmin_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                _bank.CreateAdmin(txtName.Text, txtFamilyName.Text, txtTargetUsername.Text, txtNewPassword.Text);

                ShowInfo($"Admin '{txtTargetUsername.Text}' is created");

                txtName.Clear();
                txtFamilyName.Clear();
                txtNewPassword.Clear();
            });
        }

        // Runs a bank operation, shows its error if it fails and updates the screen anyway
        private void Run(Action operation)
        {
            try
            {
                operation();

                BankStorage.Save(_bank.ToData());
            }
            catch (Exception ex) when (ex is BankException || ex is ArgumentException || ex is InvalidOperationException)
            {
                // ArgumentException adds "Parameter name: ..." on a second line, the user does not need it
                ShowError(ex.Message.Split(new[] { Environment.NewLine }, StringSplitOptions.None)[0]);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                ShowError("Could not save " + BankStorage.DataFile + ":" + Environment.NewLine + ex.Message);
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
