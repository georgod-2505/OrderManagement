using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Domain.Interfaces;
using OrderManagement.Infrastructure.Data;
using OrderManagement.WPF.Helpers;
using System.Windows;

namespace OrderManagement.WPF
{

    public partial class LoginWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly IAuditService _auditService;

        public LoginWindow(AppDbContext context, IAuditService auditService)
        {
            InitializeComponent();
            _context = context;
            _auditService = auditService;
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var username = UsernameBox.Text.Trim();
            var password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

            if (user is null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                await _auditService.LogAsync("Login", "User",
                    $"Failed login attempt for username '{username}'",
                    isFailure: true);

                MessageBox.Show("Invalid username or password.",
                    "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            CurrentSession.Instance.Login(user);
            await _auditService.LogAsync("Login", "User",
                $"User '{username}' logged in successfully", user.Id);

            var mainWindow = App.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
            Close();
        }
    }
}