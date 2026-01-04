using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;
using System.Text;
using Microsoft.JSInterop;

namespace Dailyupdate.Services
{
    public class AuthService
    {
        private readonly IJSRuntime _jsRuntime;
        private bool _isAuthenticated = false;

        public AuthService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public bool IsAuthenticated => _isAuthenticated;

        public async Task<bool> SetPinAsync(string pin)
        {
            try
            {
                var hashedPin = HashPin(pin);
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "hashedPin", hashedPin);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> VerifyPinAsync(string pin)
        {
            try
            {
                var storedHash = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "hashedPin");
                
                if (string.IsNullOrEmpty(storedHash))
                {
                    // First time setup - set the PIN
                    return await SetPinAsync(pin);
                }

                var inputHash = HashPin(pin);
                var isValid = inputHash == storedHash;
                
                if (isValid)
                {
                    _isAuthenticated = true;
                }
                
                return isValid;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> HasPinSetAsync()
        {
            try
            {
                var storedHash = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "hashedPin");
                return !string.IsNullOrEmpty(storedHash);
            }
            catch
            {
                return false;
            }
        }

        public void Logout()
        {
            _isAuthenticated = false;
        }

        public void SetAuthenticated(bool value)
        {
            _isAuthenticated = value;
        }

        private string HashPin(string pin)
        {
            // Generate a salt (in production, store this securely)
            // For simplicity, using a fixed salt here. In production, generate and store unique salt per user
            byte[] salt = Encoding.UTF8.GetBytes("MyJournalSalt2024");

            // Hash the PIN
            string hashed = Convert.ToBase64String(
                KeyDerivation.Pbkdf2(
                    password: pin,
                    salt: salt,
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: 100000,
                    numBytesRequested: 256 / 8));

            return hashed;
        }

        public async Task ResetPinAsync(string newPin)
        {
            await SetPinAsync(newPin);
        }
    }
}

