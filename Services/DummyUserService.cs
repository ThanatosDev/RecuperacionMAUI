using RecuperaciónMAUI.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
namespace RecuperaciónMAUI.Services
{
    public class DummyUserService : IUserService
    {

        // this class will save the HttpClient for try to make the HTTP request to the API
        private readonly HttpClient _client;

        // and now we'll define the JsonSerializer for try to do the request and the response
        // read and parsing
        private readonly JsonSerializerOptions _jsonSerializer;

        // the URI of the API for interact
        private const string _API_URI = "https://dummyjson.com/user/login";


        // last we defined the Constructor on we'll to insert the HTTP Client
        // like parameter
        public DummyUserService(HttpClient _client)
        {
            this._client = _client;

            // on the options for serialize and unserialize
            _jsonSerializer = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }


        public async Task<User?> PostLoginAsync(Login login)
        {
            try
            {
                // 1. Serialize the Login Object to Json for send the request to the API
                var jsonSerialize = JsonSerializer.Serialize(login, _jsonSerializer);

                // 1.2. convert the serialization into an String with the JSON way
                var request = new StringContent(jsonSerialize, System.Text.Encoding.UTF8, "application/json");


                // 2. Send the POST request to the API
                var response = await _client.PostAsync(_API_URI, request);

                // 3. Trate the API response
                // if the API's response aren't an success code of finished, we
                // return and null User object
                if (!response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR: the POST request not will finished with a successful code, please, try again!");
                    return null;
                }

                // in the case that the response have a good response
                // we need to trate this response for unserialize and convert them into an
                // user Object

                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<User>(responseContent, _jsonSerializer) ?? null;
            }
            catch(Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR: we can't confirm or send the login request to the server: {ex.Message}");
                return null;
            }
        }
    }
}
