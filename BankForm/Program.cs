using System;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace BankManager
{
    internal static class Program
    {
        private const string BANK_NAME = "Bank Manager";

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Bank bank;

            try
            {
                BankData data = BankStorage.Load();

                // No file yet means the first run: start with an empty bank
                if (data == null)
                    bank = new Bank(BANK_NAME);
                else
                    bank = new Bank(data);
            }
            catch (Exception ex) when (ex is JsonException || ex is IOException || ex is UnauthorizedAccessException || ex is FormatException || ex is BankException || ex is ArgumentException)
            {
                // Do not open the form, so a broken file is not overwritten by an empty bank
                MessageBox.Show("Could not load " + BankStorage.DataFile + ":" + Environment.NewLine + ex.Message,
                    BANK_NAME, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new BankForm(bank));
        }
    }
}
