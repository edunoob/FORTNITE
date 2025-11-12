using System;
using System.Windows;
using System.Windows.Controls;
using FORTNITE.Services;

namespace FORTNITE
{
    public partial class ViewProfileWindow : Window
    {
        private Label lblDisplayName;
        private Label lblUsername;
        private Label lblEmail;
        private Label lblJoined;
        private Label lblPrefs;

        public ViewProfileWindow()
        {
            InitializeComponent();

            lblDisplayName = (Label)FindName("lblDisplayName");
            lblUsername = (Label)FindName("lblUsername");
            lblEmail = (Label)FindName("lblEmail");
            lblJoined = (Label)FindName("lblJoined");
            lblPrefs = (Label)FindName("lblPrefs");

            UpdateProfile();

            ProfileService.Instance.ProfileSaved += Instance_ProfileSaved;
            ProfileService.Instance.ProfileDeleted += Instance_ProfileDeleted;
            Closed += ViewProfileWindow_Closed;
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void ViewProfileWindow_Closed(object sender, EventArgs e)
        {
            ProfileService.Instance.ProfileSaved -= Instance_ProfileSaved;
            ProfileService.Instance.ProfileDeleted -= Instance_ProfileDeleted;
        }

        private void Instance_ProfileSaved(object sender, EventArgs e)
        {
            Dispatcher.Invoke(UpdateProfile);
        }

        private void Instance_ProfileDeleted(object sender, EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                lblDisplayName.Content = "Sin perfil";
                lblUsername.Content = "";
                lblEmail.Content = "";
                lblJoined.Content = "";
                lblPrefs.Content = "";
            });
        }

        private void UpdateProfile()
        {
            var profile = ProfileService.Instance.GetProfile();
            if (profile == null)
            {
                lblDisplayName.Content = "Sin perfil";
                lblUsername.Content = "";
                lblEmail.Content = "";
                lblJoined.Content = "";
                lblPrefs.Content = "";
                return;
            }

            lblDisplayName.Content = profile.DisplayName ?? profile.Username;
            lblUsername.Content = "@" + (profile.Username ?? "");
            lblEmail.Content = profile.Email ?? "";
            lblJoined.Content = profile.CreatedAt.ToString("d 'de' MMMM 'de' yyyy");
            lblPrefs.Content = "Recibir novedades: " + (profile.ReceiveNewsletter ? "Sí" : "No");
        }
    }
}