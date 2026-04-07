using System;

namespace PlaywrightTests.Utils
{
    /// <summary>
    /// Test Data Factory - Centralizes all test data 
    /// Follows Factory Pattern to manage test credentials and scenarios
    /// Benefit: Changes to credentials happen in ONE place, not scattered across tests
    /// </summary>
    public class TestDataFactory
    {
        // Valid admin credentials for login tests
        private static readonly (string username, string password) AdminCredentials = 
            ("isaacamorteguitester", "Testing");

        // Valid user credentials (if needed for future tests)
        private static readonly (string username, string password) UserCredentials = 
            ("user@example.com", "UserPassword123");

        // Invalid credentials for negative test scenarios
        // private static readonly (string username, string password) InvalidCredentials = 
        //     ("invalid_user", "WrongPassword123!");

        /// <summary>
        /// Returns valid admin credentials
        /// Usage: var (username, password) = TestDataFactory.GetAdminCredentials();
        /// </summary>
        public static (string username, string password) GetAdminCredentials()
        {
            return AdminCredentials;
        }

        /// <summary>
        /// Returns valid user credentials
        /// </summary>
        public static (string username, string password) GetUserCredentials()
        {
            return UserCredentials;
        }

        /// <summary>
        /// Returns invalid credentials for negative test scenarios
        /// </summary>
        public static (string username, string password) GetInvalidCredentials()
        {
            return ("invalid_user", "WrongPassword123!");
        }
    }
}
