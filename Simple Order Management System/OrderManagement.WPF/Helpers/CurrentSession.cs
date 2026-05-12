using OrderManagement.Domain.Entities;

namespace OrderManagement.WPF.Helpers
{

    public class CurrentSession
    {
        private static CurrentSession? _instance;
        public static CurrentSession Instance => _instance ??= new CurrentSession();

        public User? CurrentUser { get; private set; }
        public bool IsLoggedIn => CurrentUser is not null;

        public string Role => CurrentUser?.Role?.Name ?? string.Empty;
        public bool IsAdmin => Role == "Admin";
        public bool IsSalesperson => Role == "Salesperson";
        public bool IsViewer => Role == "Viewer";

        public void Login(User user) => CurrentUser = user;
        public void Logout() => CurrentUser = null;
    }
}