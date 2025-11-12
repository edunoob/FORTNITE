using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using FORTNITE.Models;
using FORTNITE.Services;

namespace FORTNITE
{
    public partial class CreateProfileWindow : Window
    {
        private System.Windows.Controls.Button btnCreate;
        private System.Windows.Controls.Button btnCancel;
        private System.Windows.Controls.TextBox txtUsername;
        private System.Windows.Controls.TextBox txtDisplayName;
        private System.Windows.Controls.TextBox txtEmail;
        private System.Windows.Controls.PasswordBox pbPassword;
        private System.Windows.Controls.PasswordBox pbConfirmPassword;
        private System.Windows.Controls.CheckBox chkNewsletter;

        public CreateProfileWindow()
        {
            InitializeComponent();
            btnCreate.Click += BtnCreate_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Volver a la pantalla de bienvenida
            var welcome = new WelcomeWindow();
            welcome.Show();
            Close();
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("El nombre de usuario es obligatorio.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("El correo electrónico es obligatorio.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(pbPassword.Password))
            {
                MessageBox.Show("La contraseña es obligatoria.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (pbPassword.Password != pbConfirmPassword.Password)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var profile = new Profile
            {
                Username = txtUsername.Text.Trim(),
                DisplayName = string.IsNullOrWhiteSpace(txtDisplayName.Text) ? txtUsername.Text.Trim() : txtDisplayName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                CreatedAt = DateTime.Now,
                ReceiveNewsletter = chkNewsletter.IsChecked == true,
                AvatarPath = null,
                PasswordHash = ComputeSha256Hash(pbPassword.Password)
            };

            ProfileService.Instance.SaveProfile(profile);

            MessageBox.Show("Registro correcto. Ahora puedes iniciar sesión.", "Registro", MessageBoxButton.OK, MessageBoxImage.Information);

            // Volver a la pantalla de bienvenida después de crear perfil
            var welcome = new WelcomeWindow();
            welcome.Show();
            Close();
        }

        private static string ComputeSha256Hash(string raw)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(raw);
                var hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder();
                foreach (var b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}