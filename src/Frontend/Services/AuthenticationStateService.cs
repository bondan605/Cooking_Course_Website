using System;
using System.Threading.Tasks;
namespace Frontend.Services
{
    public class AuthenticationStateService
    {
        public event Action? OnChange;

        private bool _isUserLoggedIn = false;

        public bool IsUserLoggedIn
        {
            get => _isUserLoggedIn;
            set
            {
                if (_isUserLoggedIn != value)
                {
                    _isUserLoggedIn = value;
                    NotifyStateChanged();
                }
            }
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}