
using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using PawFect_Match.Data;
using PawFect_Match.Helpers;
using PawFect_Match.Models;
using PawFect_Match.Repositories;

namespace PawFect_Match.Services
{
    public class AuthenticationService
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        // Hash a password using PBKDF2 with SHA-256.
        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException(
                    "Password cannot be empty.");
            }

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return "PBKDF2$SHA256$" + Iterations + "$" +
                Convert.ToBase64String(salt) + "$" +
                Convert.ToBase64String(hash);
        }

        // Verify a password against its stored PBKDF2 hash.
        public bool VerifyPassword(
            string enteredPassword,
            string storedHash)
        {
            if (string.IsNullOrEmpty(enteredPassword) ||
                string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            try
            {
                string[] parts = storedHash.Split('$');

                if (parts.Length != 5 ||
                    parts[0] != "PBKDF2" ||
                    parts[1] != "SHA256")
                {
                    return false;
                }

                if (!int.TryParse(parts[2], out int iterations) ||
                    iterations < 10000 ||
                    iterations > 1000000)
                {
                    return false;
                }

                byte[] salt =
                    Convert.FromBase64String(parts[3]);

                byte[] originalHash =
                    Convert.FromBase64String(parts[4]);

                if (salt.Length != SaltSize ||
                    originalHash.Length != HashSize)
                {
                    return false;
                }

                byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                    enteredPassword,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    HashSize);

                return CryptographicOperations.FixedTimeEquals(
                    enteredHash,
                    originalHash);
            }
            catch
            {
                return false;
            }
        }

        // Validate registration information.
        public bool ValidateRegistration(
            string username,
            string email,
            string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            if (username.Trim().Length > 50 ||
                email.Trim().Length > 254)
            {
                return false;
            }

            if (password.Length < 8)
            {
                return false;
            }

            return true;
        }

        // Authenticate an existing user.
        public UserAccount Login(
            string username,
            string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
            {
                return null;
            }

            UserRepository userRepository =
                new UserRepository();

            UserAccount user =
                userRepository.GetUserByUsername(username.Trim());

            if (user == null)
                return null;

            if (!user.IsActive)
                return null;

            if (!VerifyPassword(password, user.PasswordHash))
                return null;

            SessionContext.Login(user);

            return user;
        }

        // Register a new adopter account and profile.
        public int RegisterAdopter(
            Adopter adopter,
            string password)
        {
            if (adopter == null)
            {
                throw new ArgumentNullException(nameof(adopter));
            }

            if (!ValidateRegistration(
                adopter.Username,
                adopter.Email,
                password))
            {
                throw new ArgumentException(
                    "Invalid registration information. " +
                    "Username and email are required, and password " +
                    "must contain at least 8 characters.");
            }

            // Normalize username and email.
            adopter.Username = adopter.Username.Trim();
            adopter.Email = adopter.Email.Trim();

            UserRepository userRepository =
                new UserRepository();

            AdopterRepository adopterRepository =
                new AdopterRepository();

            // Check for duplicate username.
            if (userRepository.UsernameExists(adopter.Username))
            {
                throw new InvalidOperationException(
                    "Username is already taken.");
            }

            // Check for duplicate email.
            if (userRepository.EmailExists(adopter.Email))
            {
                throw new InvalidOperationException(
                    "Email is already registered.");
            }

            // Ensure this registration creates an Adopter account.
            adopter.PasswordHash = HashPassword(password);

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        // Insert the user account.
                        userRepository.AddUser(
                            adopter,
                            connection,
                            transaction);

                        // Insert the adopter profile.
                        adopterRepository.AddAdopterProfile(
                            adopter,
                            connection,
                            transaction);

                        // Commit both inserts together.
                        transaction.Commit();

                        return adopter.UserID;
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // Preserve the original exception.
                        }

                        throw;
                    }
                }
            }
        }
    }
}
