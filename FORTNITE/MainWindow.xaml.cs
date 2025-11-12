using System.Windows;
using FORTNITE.Services;
using System.Security.Cryptography;
using System.Text;

namespace FORTNITE
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            var create = new CreateProfileWindow();
            create.Owner = this;
            create.ShowDialog();
            // al cerrar CreateProfileWindow, volvemos aquí; no hacemos nada más
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var profile = ProfileService.Instance.GetProfile();

            if (profile == null)
            {
                MessageBox.Show("Error: debes registrarte antes de iniciar sesión.", "Acceso denegado", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var inputHash = ComputeSha256Hash(pbPassword.Password);

            if (!string.Equals(inputHash, profile.PasswordHash))
            {
                MessageBox.Show("Credenciales inválidas.", "Acceso denegado", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Credenciales válidas: abrir WelcomeWindow
            var welcome = new WelcomeWindow();
            welcome.Show();
            Close();
        }

        private static string ComputeSha256Hash(string raw)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(raw ?? string.Empty);
                var hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder();
                foreach (var b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}

