using System;
using System.Security.Cryptography;

namespace BankManager
{
    internal sealed class User
    {
        private const int MAX_PASSWORD_LENGTH = 32;
        private const int MIN_PASSWORD_LENGTH = 8;
        private const int MIN_SYMBOLS_COUNT = 1;
        private const int MIN_UPPERS_COUNT = 3;
        private const int MIN_DIGITS_COUNT = 2;
        private const int SALT_BYTES = 16;
        private const int HASH_BYTES = 32;
        private const int ITERATIONS = 100000;

        // Usernames are compared without case everywhere: "Miha" and "miha" are the same user.
        // Bank uses the same comparer for its dictionary, so the rule lives in one place
        public static readonly StringComparer UsernameComparer = StringComparer.OrdinalIgnoreCase;

        private byte[] _salt;
        private string _passwordHash;

        public string Name { get; }
        public string FamilyName { get; }
        public string Username { get; }
        public Role Role { get; }
        public string FullName => Name + " " + FamilyName;

        public User(string name, string familyName, Role role, string username, string password)
        {
            TextValidation(name, nameof(name));
            TextValidation(familyName, nameof(familyName));
            UsernameValidation(username);
            PasswordValidation(password);

            Name = name;
            FamilyName = familyName;
            Role = role;
            Username = username;
            _salt = MakeSalt();
            _passwordHash = MakeHash(password, _salt);
        }

        public User(UserData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            TextValidation(data.Name, nameof(data.Name));
            TextValidation(data.FamilyName, nameof(data.FamilyName));
            UsernameValidation(data.Username);
            TextValidation(data.Salt, nameof(data.Salt));
            TextValidation(data.PasswordHash, nameof(data.PasswordHash));

            Name = data.Name;
            FamilyName = data.FamilyName;
            Username = data.Username;
            Role = data.Role;
            _salt = Convert.FromBase64String(data.Salt);
            _passwordHash = data.PasswordHash;
        }

        // The one rule for a valid username. Bank calls it too before looking a user up
        public static void UsernameValidation(string username)
        {
            TextValidation(username, nameof(username));
        }

        private static void TextValidation(string value, string paramName)
        {
            if (value == null)
                throw new ArgumentNullException(paramName);

            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(paramName + " cannot be empty", paramName);
        }

        private static byte[] MakeSalt()
        {
            byte[] salt = new byte[SALT_BYTES];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            return salt;
        }

        private static string MakeHash(string password, byte[] salt)
        {
            byte[] hash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, ITERATIONS, HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(HASH_BYTES);
            }

            return Convert.ToBase64String(hash);
        }

        private static void PasswordValidation(string password)
        {
            if (password == null)
                throw new ArgumentNullException(nameof(password));

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException(nameof(password) + " cannot be empty", nameof(password));

            if (password.Length < MIN_PASSWORD_LENGTH)
                throw new ArgumentException(nameof(password) + " must be at least " + MIN_PASSWORD_LENGTH + " characters long", nameof(password));

            if (password.Length > MAX_PASSWORD_LENGTH)
                throw new ArgumentException(nameof(password) + " must be at most " + MAX_PASSWORD_LENGTH + " characters long", nameof(password));

            int symbolsCount = 0;
            int uppersCount = 0;
            int digitsCount = 0;

            foreach (char c in password)
            {
                if (!char.IsLetterOrDigit(c))
                    symbolsCount++;
                if (char.IsUpper(c))
                    uppersCount++;
                if (char.IsDigit(c))
                    digitsCount++;
            }

            if (symbolsCount < MIN_SYMBOLS_COUNT)
                throw new ArgumentException(nameof(password) + $" must have at least {MIN_SYMBOLS_COUNT} special symbol(s) in it", nameof(password));

            if (uppersCount < MIN_UPPERS_COUNT)
                throw new ArgumentException(nameof(password) + $" must have at least {MIN_UPPERS_COUNT} upper case letter(s) in it", nameof(password));

            if (digitsCount < MIN_DIGITS_COUNT)
                throw new ArgumentException(nameof(password) + $" must have at least {MIN_DIGITS_COUNT} digit(s) in it", nameof(password));
        }

        public UserData ToData()
        {
            UserData data = new UserData
            {
                Name = Name,
                FamilyName = FamilyName,
                Username = Username,
                Role = Role,
                Salt = Convert.ToBase64String(_salt),
                PasswordHash = _passwordHash
            };

            return data;
        }

        public bool CheckPassword(string password)
        {
            if (password == null)
                throw new ArgumentNullException(nameof(password));

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException(nameof(password) + " cannot be empty", nameof(password));

            return MakeHash(password, _salt) == _passwordHash;
        }

        public void ChangePassword(string oldPassword, string newPassword)
        {
            if (oldPassword == null)
                throw new ArgumentNullException(nameof(oldPassword));

            if (string.IsNullOrWhiteSpace(oldPassword))
                throw new ArgumentException(nameof(oldPassword) + " cannot be empty", nameof(oldPassword));

            PasswordValidation(newPassword);

            if (MakeHash(oldPassword, _salt) != _passwordHash)
                throw new InvalidOperationException("The old password you entered does not match the current password");

            _salt = MakeSalt();
            _passwordHash = MakeHash(newPassword, _salt);
        }

        public void ResetPassword(string newPassword)
        {
            PasswordValidation(newPassword);

            _salt = MakeSalt();
            _passwordHash = MakeHash(newPassword, _salt);
        }

        public override bool Equals(object obj)
        {
            return obj is User other && UsernameComparer.Equals(Username, other.Username);
        }

        public override int GetHashCode()
        {
            return UsernameComparer.GetHashCode(Username);
        }

        public override string ToString()
        {
            return $"Full name:{FullName}, Role:{Role}, Username:{Username}";
        }
    }
}
