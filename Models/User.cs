using RecuperaciónMAUI.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace RecuperaciónMAUI.Models
{
    public class User : NotifyBase
    {
        private string _accessToken;
        private string _refreshToken;
        private int _id;
        private string _username;
        private string _email;
        private string _firstName;
        private string _lastName;
        private string _gender;
        private string _image;

        // getters and setters properties declaration
        public string AccessToken
        {
            get => _accessToken;
            set
            {
                _accessToken = value;
            }
        }

        public string RefreshToken
        {
            get => _refreshToken;
            set
            {
                _refreshToken = value;
            }
        }

        public int Id
        {
            get => _id;
            set
            {
                _id = value;
            }
        }

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
            }
        }

        public string FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value;
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                _lastName = value;
            }
        }

        public string Gender
        {
            get => _gender;
            set
            {
                _gender = value;
            }
        }

        public string Image
        {
            get => _image;
            set
            {
                _image = value;
            }
        }
    }
}
