
using System;
using PawFect_Match.Helpers;

namespace PawFect_Match.Services
{
    public class AuthorizationService
    {
        public void RequireLogin()
        {
            if (!SessionContext.IsLoggedIn)
            {
                throw new UnauthorizedAccessException(
                    "You must log in to perform this action.");
            }
        }

        public void RequireAdmin()
        {
            RequireLogin();

            if (!SessionContext.IsAdmin)
            {
                throw new UnauthorizedAccessException(
                    "Only administrators can perform this action.");
            }
        }

        public void RequireAdopter()
        {
            RequireLogin();

            if (!SessionContext.IsAdopter)
            {
                throw new UnauthorizedAccessException(
                    "Only adopters can perform this action.");
            }
        }
    }
}
