using System;
using FORTNITE.Models;

namespace FORTNITE.Services
{
    // Servicio sencillo en memoria para un único perfil (puedes extenderlo a lista/DB más adelante)
    public class ProfileService
    {
        private static readonly ProfileService _instance = new ProfileService();
        public static ProfileService Instance => _instance;

        public Action<object, EventArgs> ProfileDeleted { get; internal set; }

        private Profile _profile;

        public event EventHandler ProfileSaved;

        public void SaveProfile(Profile profile)
        {
            _profile = profile;
            ProfileSaved?.Invoke(this, EventArgs.Empty);
        }

        public Profile GetProfile() => _profile;
    }
}