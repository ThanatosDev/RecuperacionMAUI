using RecuperaciónMAUI.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

using System.Text.Json.Serialization;

namespace RecuperaciónMAUI.Models
{
    public class Login : NotifyBase
    {
        // properties definitions
        private string _username;
        private string _password;

        private const int _expiresInMin = 30;


        // getters and setters

        [JsonPropertyName("username")]
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }

        [JsonPropertyName("password")]
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(_password));
            }
        }

        [JsonPropertyName("expiresInMins")]
        public int ExpiresInMin
        {
            get => _expiresInMin;
        }
    }
}
