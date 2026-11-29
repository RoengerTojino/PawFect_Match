using PawFect_Match.Helpers;
using PawFect_Match.Models;
using PawFect_Match.Repositories;
using System;
using System.Security.Cryptography;
using System.Data.SqlClient;
using PawFect_Match.Data;

namespace PawFect_Match.Services
{
    public class AuthenticationService
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        // Hash a password before storing it
        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException(
                    "Password cannot be empty.");
            }

            byte[] salt = new byte[SaltSize];

            using (RandomNumberGenerator generator =
                RandomNumberGenerator.Create())
            {
                generator.GetBytes(salt);
            }

            using (Rfc2898DeriveBytes pbkdf2 =
                new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);

                return "PBKDF2$" + Iterations + "$" +
                    Convert.ToBase64String(salt) + "$" +
                    Convert.ToBase64String(hash);
            }
        }

        // Verify a password during login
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

                if (parts.Length != 4 || parts[0] != "PBKDF2")
                {
                    return false;
                }

                int iterations = int.Parse(parts[1]);

                if (iterations < 10000 || iterations > 1000000)
                {
                    return false;
                }

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] originalHash =
                    Convert.FromBase64String(parts[3]);

                if (salt.Length != SaltSize ||
                    originalHash.Length != HashSize)
                {
                    return false;
                }

                using (Rfc2898DeriveBytes pbkdf2 =
                    new Rfc2898DeriveBytes(
                        enteredPassword, salt, iterations))
                {
                    byte[] enteredHash = pbkdf2.GetBytes(HashSize);

                    int difference = 0;

                    for (int i = 0; i < HashSize; i++)
                    {
                        difference |=
                            enteredHash[i] ^ originalHash[i];
                    }

                    return difference == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        // Basic registration validation
        public bool ValidateRegistration(
            string username,
            string email,
            string password)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            if (password.Length < 8)
            {
                return false;
            }

            return true;
        }


        public UserAccount Login(string username, string password)
        {
            UserRepository userRepository = new UserRepository();

            UserAccount user = userRepository.GetUserByUsername(username);

            // Check if the account exists
            if (user == null)
            {
                return null;
            }

            // Check if the account is active
            if (!user.IsActive)
            {
                return null;
            }

            // Verify the password
            if (!VerifyPassword(password, user.PasswordHash))
            {
                return null;
            }

            // Login successful
            SessionContext.Login(user);
            return user;
        }

        // Register a new adopter account and profile
        public int RegisterAdopter(Adopter adopter, string password)
        {
            if (adopter == null)
            {
                throw new ArgumentNullException("adopter");
            }

            if (!ValidateRegistration(
                adopter.Username,
                adopter.Email,
                password))
            {
                throw new ArgumentException(
                    "Invalid registration information. Password must contain at least 8 characters.");
            }

            UserRepository userRepository = new UserRepository();
            AdopterRepository adopterRepository = new AdopterRepository();

            // Check for duplicate username
            if (userRepository.UsernameExists(adopter.Username))
            {
                throw new InvalidOperationException(
                    "Username is already taken.");
            }

            // Check for duplicate email
            if (userRepository.EmailExists(adopter.Email))
            {
                throw new InvalidOperationException(
                    "Email is already registered.");
            }

            // Hash the password before saving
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
                        // Save the user account first
                        userRepository.AddUser(
                            adopter,
                            connection,
                            transaction);

                        // Save the adopter profile using the generated UserID
                        adopterRepository.AddAdopterProfile(
                            adopter,
                            connection,
                            transaction);

                        // Save both records permanently
                        transaction.Commit();

                        return adopter.UserID;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

    }
}
