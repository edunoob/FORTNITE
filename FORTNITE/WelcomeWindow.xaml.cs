using System;
using System.Windows;
using FORTNITE.Services;

namespace FORTNITE
{
    public partial class WelcomeWindow : Window
    {
        public WelcomeWindow()
        {
            InitializeComponent();

            btnCrearPerfil.Click += BtnCrearPerfil_Click;
            btnVerPerfil.Click += BtnVerPerfil_Click;
            btnBorrarPerfil.Click += BtnBorrarPerfil_Click;
            btnCerrarSesion.Click += BtnCerrarSesion_Click;
        }

        private void BtnCrearPerfil_Click(object sender, RoutedEventArgs e)
        {
            var create = new CreateProfileWindow();
            create.Owner = this;
            create.ShowDialog();
        }

        private void BtnVerPerfil_Click(object sender, RoutedEventArgs e)
        {
            var view = new ViewProfileWindow();
            view.Owner = this;
            view.ShowDialog();
        }

        private void BtnBorrarPerfil_Click(object sender, RoutedEventArgs e)
        {
            var profile = ProfileService.Instance.GetProfile();
            if (profile == null)
            {
                MessageBox.Show("No hay perfil para borrar.", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var res = MessageBox.Show("¿Eliminar el perfil de forma permanente?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res != MessageBoxResult.Yes) return;

            ProfileService.Instance.DeleteProfile();

            MessageBox.Show("Perfil eliminado.", "Información", MessageBoxButton.OK, MessageBoxImage.Information);

            // Volver a la ventana de inicio de sesión
            var login = new MainWindow();
            login.Show();
            Close();
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            // Volver a la pantalla de login sin borrar perfil
            var login = new MainWindow();
            login.Show();
            Close();
        }
    }
}