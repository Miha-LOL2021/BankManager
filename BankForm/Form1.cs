using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project3
{
    public partial class Form1 : Form
    {
        BindingList<BankAccount> listBankAccounts = new BindingList<BankAccount>();

        private BankAccount currentUser;

        private bool isAdmin;

        public Form1()
        {
            InitializeComponent();

            BankAccountGrid.AllowUserToAddRows = false;

            loadAccounts();

            BankAccountGrid.DataSource = listBankAccounts;

            Amount.Maximum = 1000000;

            foreach (var account in listBankAccounts)
            {
                account.unShowPassword();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void InterestRate_ValueChanged(object sender, EventArgs e)
        {

        }
        private void label1_Click_3(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (TextBoxPasswordCreate.Text == "")
            {
                messageBox("Account must have any password. Please enter a password", "Creation Failed");
            }
            else if (TextBoxPasswordCreate.Text.Length < 8 || TextBoxPasswordCreate.Text.Length > 16)
            {
                messageBox("Password must have at list 8 digits and less than 16 digits", "Creation Failed");
            }
            else
            {
                if (InterestRate.Value > 0)
                {
                    BankAccount account = new SavingsAccount(OwnerName.Text, InterestRate.Value, TextBoxPasswordCreate.Text);

                    addToList(account);
                    if (isAdmin)
                        account.showPassword();

                    OwnerName.Clear();
                    TextBoxPasswordCreate.Clear();
                    InterestRate.Value = 0;
                }
                else
                {
                    BankAccount account = new BankAccount(OwnerName.Text, TextBoxPasswordCreate.Text);

                    addToList(account);
                    if (isAdmin)
                        account.showPassword();

                    OwnerName.Clear();
                    TextBoxPasswordCreate.Clear();
                }
            }
        }

        private void refreshAndSaveGrid()
        {
            string jsonString = JsonSerializer.Serialize(listBankAccounts);
            File.WriteAllText("accounts.json", jsonString);

            BankAccountGrid.DataSource = null;
            BankAccountGrid.DataSource = listBankAccounts;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (currentUser != null || isAdmin)
            {
                if (isAdmin)
                {
                    if (BankAccountGrid.SelectedRows.Count > 0)
                    {
                        List<BankAccount> accountsToRemove = new List<BankAccount>();

                        foreach (DataGridViewRow row in BankAccountGrid.SelectedRows)
                        {
                            if (row.DataBoundItem is BankAccount account)
                            {
                                accountsToRemove.Add(account);
                            }
                        }

                        foreach (BankAccount account in accountsToRemove)
                        {
                            listBankAccounts.Remove(account);
                        }

                        BankAccountGrid.CurrentCell = null;
                        refreshAndSaveGrid();
                    }
                    else
                    {
                        messageBox("Please select at least one row to delete.", "Deletion Failed");
                    }
                }
                else
                {
                    messageBox("You do not have permission to delete this account", "Deletion Failed");
                }
            }
            else
            {
                messageBox("To perform any actions you need to login", "Operation failed");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            bool isNameWasRight = false;
            bool isPasswordWasRight = false;

            if (TextBoxNameCheck.Text != "" || TextBoxPasswordCheck.Text != "")
            {
                if (!isAdminCheck(TextBoxNameCheck.Text, TextBoxPasswordCheck.Text))
                {
                    foreach (BankAccount account in listBankAccounts)
                    {
                        if (account.owner == TextBoxNameCheck.Text)
                        {
                            var result = account.passwordCheck(TextBoxPasswordCheck.Text);
                            var (msg, titleMsg) = result.Value;

                            if (titleMsg == "Login Successfully")
                            {
                                currentUser = account;

                                MessageBox.Show(msg, titleMsg, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                                isPasswordWasRight = true;

                                TextBoxPasswordCheck.Clear();
                                TextBoxNameCheck.Clear();

                                foreach (var acc in listBankAccounts)
                                {
                                    acc.unShowPassword();
                                }

                                isAdmin = false;
                            }

                            isNameWasRight = true;
                        }
                    }
                }

                if (isAdmin)
                {
                    MessageBox.Show("Login as Admin complete", "Login Successfully", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                    TextBoxPasswordCheck.Clear();
                    TextBoxNameCheck.Clear();
                }
                else
                {
                    if (!isNameWasRight || !isPasswordWasRight)
                    {
                        messageBox("Wrong name or wrong password. Please try again", "Login Failed");

                        isNameWasRight = false;
                        isPasswordWasRight = false;
                    }
                }

                refreshAndSaveGrid();
            }
            else
            {
                messageBox("You don't enter any name or password. Please enter password and name", "Login Failed");
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (currentUser != null || isAdmin)
            {
                if (isAdmin)
                {
                    listBankAccounts.Clear();
                    refreshAndSaveGrid();
                }
                else
                {
                    messageBox("You do not have permission to delete all accounts", "Deletion Failed");
                }
            }
            else
            {
                messageBox("To perform any actions you need to login", "Operation failed");
            }
        }

        private void DeleteYourAccount_Click(object sender, EventArgs e)
        {
            if (currentUser != null || isAdmin)
            {
                listBankAccounts.Remove(currentUser);
                refreshAndSaveGrid();
            }
            else
            {
                messageBox("To perform any actions you need to login", "Operation failed");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (isAdmin)
            {
                if (BankAccountGrid.CurrentRow?.DataBoundItem is BankAccount account)
                {
                    var result = account.deposit(Amount.Value);
                    if (result.HasValue)
                    {
                        var (msg, titleMsg) = result.Value;
                        messageBox(msg, titleMsg);
                    }

                    refreshAndSaveGrid();
                }
                else
                {
                    messageBox("Please select an account first", "No Account Selected");
                }
            }
            else if (currentUser != null)
            {
                var result = currentUser.deposit(Amount.Value);

                if (result.HasValue)
                {
                    var (msg, titleMsg) = result.Value;
                    messageBox(msg, titleMsg);
                }

                refreshAndSaveGrid();
            }
            else
            {
                messageBox("To perform any actions you need to login", "Operation failed");
            }
        }
            

        private void button3_Click(object sender, EventArgs e)
        {
            if (isAdmin)
            {
                if (BankAccountGrid.CurrentRow?.DataBoundItem is BankAccount account)
                {
                    var result = account.withdraw(Amount.Value);
                    if (result.HasValue)
                    {
                        var (msg, titleMsg) = result.Value;
                        messageBox(msg, titleMsg);
                    }

                    refreshAndSaveGrid();
                }
                else
                {
                    messageBox("Please select an account first", "No Account Selected");
                }
            }
            else if (currentUser != null)
            {
                var result = currentUser.withdraw(Amount.Value);
                if (result.HasValue)
                {
                    var (msg, titleMsg) = result.Value;
                    messageBox(msg, titleMsg);
                }

                refreshAndSaveGrid();
            }
            else
            {
                messageBox("To perform any actions you need to login", "Operation failed");
            }
        }

        public void addToList(BankAccount bankAccount)
        {
            if (bankAccount.owner.Length > 1 && bankAccount.owner.Any(char.IsLetter))
            {
                listBankAccounts.Add(bankAccount);
                refreshAndSaveGrid();
            }
            else
            {
                messageBox("Please enter your real name", "Creation Failed");
            }
        }

        public void loadAccounts()
        {
            if (File.Exists("accounts.json"))
            {
                string jsonString = File.ReadAllText("accounts.json");

                List<BankAccount> accounts =
                    JsonSerializer.Deserialize<List<BankAccount>>(jsonString)
                    ?? new List<BankAccount>();

                listBankAccounts = new BindingList<BankAccount>(accounts);
            }
        }

        public void messageBox(string msg, string titleMsg)
        {
            MessageBox.Show(msg, titleMsg, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public bool isAdminCheck(string owner, string password)
        {
            if (owner == "Admin" && password == "admin123")
            {
                isAdmin = true;

                foreach (var account in listBankAccounts)
                {
                    account.showPassword();
                }

                return true;
            }

            return false;
        }
    }
}