using RecuperaciónMAUI.Helpers;
using RecuperaciónMAUI.Models;
using RecuperaciónMAUI.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace RecuperaciónMAUI.ViewModels
{
    public class UserViewModel : NotifyBase
    {

        private string _username;
        private string _password;

        // 1.1 declare the UserService into our ViewModel clas
        private readonly IUserService _userService;


        public string Username
        {
            get => _username;
            set => _username = value;
        }
        private string Password
        {
            get => _password;
            set => _password = value;
        }

        // ICommand for do the link between the ViewModel and the View
        public ICommand DoPostRequest { get; }



        public UserViewModel(IUserService userService)
        {
            _userService = userService;
            DoPostRequest = new Command(OnDoPostRequest);
        }

        private async void OnDoPostRequest(object obj)
        {
            // 1. Get the information in the View's fields

            // 2. Execute the POST sending
            await Shell.Current.DisplayAlertAsync("Debug", "Debug:" + _username + ", " + _password, "OK");
            await SendPostRequestAsync(Username, Password);
        }

        public async Task<User> SendPostRequestAsync(string username, string password)
        {
            // 1. Send request parsing an Login object
            Login login = new Login();

            login.Username = username;
            login.Password = password;

            User? response = await _userService.PostLoginAsync(login);


            // 2. Receive response from the API, and last parse into an User Object
            // (all of this are manage into the Service class)
            return response;
        }


    }
}
