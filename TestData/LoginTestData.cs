namespace AppiumCSharpFramework.TestData
{
    public static class LoginTestData
    {
        public const string ValidUsername = "bob@example.com";
        public const string ValidPassword = "10203040";

        public const string InvalidUsername = "invalid@example.com";
        public const string InvalidPassword = "wrongpassword";

        public const string LockedUsername = "alice@example.com";
    }
}