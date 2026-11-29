
using System;
using PawFect_Match.Models;

namespace PawFect_Match.Helpers
{
    public static class SessionContext
    {
        public static UserAccount CurrentUser { get; private set; }

        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        public static bool IsAdmin
        {
            get
            {
                return CurrentUser != null &&
                       CurrentUser.Role == UserRole.Admin;
            }
        }

        public static bool IsAdopter
        {
            get
            {
                return CurrentUser != null &&
                       CurrentUser.Role == UserRole.Adopter;
            }
        }

        public static void Login(UserAccount user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (!user.IsActive)
                throw new InvalidOperationException(
                    "Inactive accounts cannot start a session.");

            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
