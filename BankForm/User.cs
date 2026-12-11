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
        private const int MIN_USERNAME_LENGTH = 3;
        private const int MAX_USERNAME_LENGTH = 20;
        private const int MAX_NAME_LENGTH = 50;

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
            RoleValidation(role);
            PasswordValidation(password);

            Name = NormalizeName(name, nameof(name));
            FamilyName = NormalizeName(familyName, nameof(familyName));
            Role = role;
            Username = NormalizeUsername(username);
            _salt = MakeSalt();
            _passwordHash = MakeHash(password, _salt);
        }

        // Data from the file goes through the same rules as a new user
        public User(UserData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            RoleValidation(data.Role);
            TextValidation(data.Salt, nameof(data.Salt));
            TextValidation(data.PasswordHash, nameof(data.PasswordHash));

            byte[] salt = Convert.FromBase64String(data.Salt);

            if (salt.Length != SALT_BYTES)
                throw new ArgumentException(nameof(data.Salt) + $" must be {SALT_BYTES} bytes long", nameof(data.Salt));

            Name = NormalizeName(data.Name, nameof(data.Name));
            FamilyName = NormalizeName(data.FamilyName, nameof(data.FamilyName));
            Username = NormalizeUsername(data.Username);
            Role = data.Role;
            _salt = salt;
            _passwordHash = data.PasswordHash;
        }

        // The one rule for usernames. Everything that takes a username from outside (register, login,
        // reset password, delete) goes through it: spaces around it are cut off, then the rules are checked
        public static string NormalizeUsername(string username)
        {
            TextValidation(username, nameof(username));

            username = username.Trim();

            if (username.Length < MIN_USERNAME_LENGTH || username.Length > MAX_USERNAME_LENGTH)
                throw new ArgumentException(nameof(username) + $" must be {MIN_USERNAME_LENGTH} to {MAX_USERNAME_LENGTH} characters long", nameof(username));

            foreach (char c in username)
                if (!IsUsernameChar(c))
                    throw new ArgumentException(nameof(username) + " can only have latin letters, digits, '_', '.' and '-' in it", nameof(username));

            return username;
        }

        private static bool IsUsernameChar(char c)
        {
            return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_' || c == '.' || c == '-';
        }

        private static string NormalizeName(string name, string paramName)
        {
            TextValidation(name, paramName);

            name = name.Trim();

            if (name.Length > MAX_NAME_LENGTH)
                throw new ArgumentException(paramName + $" must be at most {MAX_NAME_LENGTH} characters long", paramName);

            return name;
        }

        // A role from the file can be any number, not only Customer or Admin
        private static void RoleValidation(Role role)
        {
            if (!Enum.IsDefined(typeof(Role), role))
                throw new ArgumentException($"Unknown role '{role}'", nameof(role));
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
