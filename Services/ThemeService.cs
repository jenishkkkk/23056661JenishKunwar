using Microsoft.JSInterop;

namespace Dailyupdate.Services
{
    public class ThemeService
    {
        private readonly IJSRuntime _jsRuntime;
        private bool _isDarkMode = false;
        public event Action? OnThemeChanged;

        public ThemeService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
            LoadThemePreference();
        }

        public bool IsDarkMode
        {
            get => _isDarkMode;
            private set
            {
                if (_isDarkMode != value)
                {
                    _isDarkMode = value;
                    OnThemeChanged?.Invoke();
                }
            }
        }

        private async void LoadThemePreference()
        {
            try
            {
                var savedTheme = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "theme");
                IsDarkMode = savedTheme == "dark";
                await ApplyTheme(IsDarkMode);
            }
            catch
            {
                // Default to light mode if unable to load preference
                IsDarkMode = false;
            }
        }

        public async Task ToggleTheme()
        {
            IsDarkMode = !IsDarkMode;
            await ApplyTheme(IsDarkMode);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "theme", IsDarkMode ? "dark" : "light");
        }

        public async Task SetTheme(bool isDark)
        {
            IsDarkMode = isDark;
            await ApplyTheme(IsDarkMode);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "theme", IsDarkMode ? "dark" : "light");
        }

        private async Task ApplyTheme(bool isDark)
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync("applyTheme", isDark ? "dark" : "light");
            }
            catch
            {
                // Handle error if JS interop fails
            }
        }

        public string GetThemeClass() => IsDarkMode ? "dark-theme" : "light-theme";
    }
}

