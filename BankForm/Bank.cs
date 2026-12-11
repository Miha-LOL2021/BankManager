using System;
using System.Collections.Generic;

namespace BankManager
{
    internal sealed class Bank
    {
        private readonly List<BankAccount> _accounts = new List<BankAccount>();
        private readonly Dictionary<string, User> _users = new Dictionary<string, User>(User.UsernameComparer);

        private User _currentUser;

        public string Name { get; }
        public string CurrentUser => _currentUser?.Username;
        public bool IsAdmin => _currentUser?.Role == Role.Admin;

        public Bank(string name)
        {
            NameValidation(name);

            Name = name;
        }

        public Bank(BankData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            NameValidation(data.Name);

            if (data.Users == null)
                throw new ArgumentNullException(nameof(data.Users));

            foreach (UserData userData in data.Users)
                if (userData == null)
                    throw new ArgumentException(nameof(data.Users) + " cannot have a null element", nameof(data.Users));

            if (data.Accounts == null)
                throw new ArgumentNullException(nameof(data.Accounts));

            foreach (AccountData accountData in data.Accounts)
                if (accountData == null)
                    throw new ArgumentException(nameof(data.Accounts) + " cannot have a null element", nameof(data.Accounts));

            Name = data.Name;

            foreach (UserData userData in data.Users)
            {
                User user = new User(userData);

                RequireFreeUsername(user.Username);

                _users.Add(user.Username, user);
            }

            // The same rules as when the bank is used: one account per user, and every account number is unique
            HashSet<Guid> accountNumbers = new HashSet<Guid>();

            foreach (AccountData accountData in data.Accounts)
            {
                User owner = GetUser(accountData.OwnerUsername);

                if (FindAccountOf(owner) != null)
                    throw new AccountAlreadyExistsException($"User '{owner.Username}' has more than one account in the file");

                if (!accountNumbers.Add(accountData.AccountNumber))
                    throw new ArgumentException($"Account number {accountData.AccountNumber} is used more than once in the file", nameof(data.Accounts));

                if (accountData.InterestRateInPercent.HasValue)
                    _accounts.Add(new SavingsAccount(accountData, owner));
                else
                    _accounts.Add(new BankAccount(accountData, owner));
            }
        }

        public BankData ToData()
        {
            List<AccountData> accounts = new List<AccountData>();

            foreach (BankAccount account in _accounts)
                accounts.Add(account.ToData());

            List<UserData> users = new List<UserData>();

            foreach (User user in _users.Values)
                users.Add(user.ToData());

            BankData data = new BankData
            {
                Name = Name,
                Accounts = accounts,
                Users = users
            };

            return data;
        }

        public bool Login(string username, string password)
        {
            // A username that breaks the rules can't belong to anyone. Answer the same way as for a wrong
            // username or password, so the login screen doesn't tell what exactly was wrong
            try
            {
                username = User.NormalizeUsername(username);
            }
            catch (ArgumentException)
            {
                return false;
            }

            if (password == null)
                throw new ArgumentNullException(nameof(password));

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException(nameof(password) + " cannot be empty", nameof(password));

            if (!_users.TryGetValue(username, out User user))
                return false;

            if (user.CheckPassword(password))
            {
                _currentUser = user;

                return true;
            }

            return false;
        }

        public void Logout()
        {
            RequireLogin();

            _currentUser = null;
        }

        public void Deposit(decimal amount)
        {
            RequireLogin();

            GetAccountOf(_currentUser).Deposit(amount);
        }

        public void Withdraw(decimal amount)
        {
            RequireLogin();

            GetAccountOf(_currentUser).Withdraw(amount);
        }

        public Role RegisterCustomer(string name, string familyName, string username, string password)
        {
            RequireFreeUsername(username);

            // The very first user of the bank becomes its admin
            if (_users.Count == 0)
            {
                CreateAdmin(name, familyName, username, password);

                return Role.Admin;
            }

            AddUser(new User(name, familyName, Role.Customer, username, password));

            return Role.Customer;
        }

        public void CreateAdmin(string name, string familyName, string username, string password)
        {
            if (_users.Count != 0)
                RequireAdmin();

            RequireFreeUsername(username);

            AddUser(new User(name, familyName, Role.Admin, username, password));
        }

        // The key is the username after User has cleaned it up, so " Miha " and "miha" end up as one user
        private void AddUser(User user)
        {
            _users.Add(user.Username, user);
        }

        public void OpenAccount()
        {
            RequireLogin();
            RequireNoAccount();

            _accounts.Add(new BankAccount(_currentUser));
        }

        public void OpenSavingsAccount(decimal interestRateInPercent)
        {
            RequireLogin();
            RequireNoAccount();

            _accounts.Add(new SavingsAccount(_currentUser, interestRateInPercent));
        }

        public void DeleteAccount(string username)
        {
            RequireAdmin();

            User user = GetUser(username);

            _accounts.Remove(GetAccountOf(user));

            if (user.Equals(_currentUser))
                Logout();
        }

        public void DeleteAccountAndUser(string username)
        {
            RequireAdmin();

            User user = GetUser(username);

            RemoveUser(user);
        }

        public void DeleteCurrentAccount()
        {
            RequireLogin();

            _accounts.Remove(GetAccountOf(_currentUser));

            Logout();
        }

        public void DeleteCurrentAccountAndUser()
        {
            RequireLogin();

            RemoveUser(_currentUser);
        }

        // Rows for the accounts table: admin sees all accounts, customer sees only his own
        public List<AccountInfo> GetVisibleAccounts()
        {
            RequireLogin();

            List<AccountInfo> rows = new List<AccountInfo>();

            foreach (BankAccount account in _accounts)
                if (IsAdmin || account.Owner.Equals(_currentUser))
                    rows.Add(new AccountInfo(account));

            return rows;
        }

        public void ChangePassword(string oldPassword, string newPassword)
        {
            RequireLogin();

            _currentUser.ChangePassword(oldPassword, newPassword);
        }

        public void ResetPassword(string username, string newPassword)
        {
            RequireAdmin();

            GetUser(username).ResetPassword(newPassword);
        }

        // Removes the user and his account (if he has one). The last admin cannot be removed
        private void RemoveUser(User user)
        {
            RequireNotLastAdmin(user);

            BankAccount account = FindAccountOf(user);

            if (account != null)
                _accounts.Remove(account);

            _users.Remove(user.Username);

            if (user.Equals(_currentUser))
                Logout();
        }

        private void RequireLogin()
        {
            if (_currentUser == null)
                throw new NotLoggedInException("You must log in to perform this operation");
        }

        private void RequireAdmin()
        {
            RequireLogin();

            if (_currentUser.Role != Role.Admin)
                throw new PermissionDeniedException("You must be an admin to perform this operation");
        }

        private void RequireFreeUsername(string username)
        {
            username = User.NormalizeUsername(username);

            if (_users.ContainsKey(username))
                throw new UsernameTakenException($"Username '{username}' is already taken");
        }

        private void RequireNoAccount()
        {
            if (FindAccountOf(_currentUser) != null)
                throw new AccountAlreadyExistsException($"User '{_currentUser.Username}' already has an account");
        }

        private void RequireNotLastAdmin(User user)
        {
            if (user.Role != Role.Admin)
                return;

            int adminsCount = 0;

            foreach (User existingUser in _users.Values)
                if (existingUser.Role == Role.Admin)
                    adminsCount++;

            if (adminsCount <= 1)
                throw new LastAdminException("The last admin of the bank cannot be deleted");
        }

        private static void NameValidation(string name)
        {
            if (name == null)
                throw new ArgumentNullException(nameof(name));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(nameof(name) + " cannot be empty", nameof(name));
        }

        private User GetUser(string username)
        {
            username = User.NormalizeUsername(username);

            if (!_users.TryGetValue(username, out User user))
                throw new UserNotFoundException($"User '{username}' is not found");

            return user;
        }

        // Returns the account of the user, or null if the user has no account
        private BankAccount FindAccountOf(User user)
        {
            foreach (BankAccount account in _accounts)
                if (account.Owner.Equals(user))
                    return account;

            return null;
        }

        private BankAccount GetAccountOf(User user)
        {
            BankAccount account = FindAccountOf(user);

            if (account == null)
                throw new AccountNotFoundException($"User '{user.Username}' does not have an account");

            return account;
        }

        public override string ToString()
        {
            return $"Name:{Name}, Current user:{_currentUser}";
        }
    }
}
