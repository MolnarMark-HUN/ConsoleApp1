using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ServerConnection
    {
        public HttpClient Client = new HttpClient();
        string baseurl = "";
        public ServerConnection(string url)
        {
            if (url.StartsWith("https://")) throw new ArgumentException("Hibás url");
            baseurl = url;
            Client.BaseAddress = new Uri(baseurl);
        }
        public async Task<List<Arts>> GetArtworks(){
            List<Arts> resault = new List<Arts>();
            string url = baseurl + "/artworks";
            try
            {
                HttpResponseMessage response = await Client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                resault = JsonSerializer.Deserialize<List<Arts>>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }
            return resault;
            }
        public async Task<Message> Register (string username,string password)
        {
            Message message = new Message();
            string url = baseurl + "/register";
            try
            {
                var jsondata = new
                {
                    username = username,
                    password = password
                };
                string jsonString = JsonSerializer.Serialize(jsondata);
                HttpContent content = new StringContent(jsonString);
                HttpResponseMessage response = await Client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                message = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStringAsync());

            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }
            return message;
        }
        public async Task<List<Arts>> Login(string username,string password)
        {
            string url = baseurl + "/login";
            using var client = new HttpClient();
            var LoginData = new
            {
                username = username,
                password = password
            };
            HttpResponseMessage response = await client.PostAsJsonAsync(
                url,
                LoginData
                );
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Hibás felhasználónév vagy jelszó!");
            }
            var artworks = await response.Content.ReadFromJsonAsync<List<Arts>>();
            return artworks ?? new List<Arts>();
        }
        public async Task<List<Arts>> Delete(int Id)
        {
            List<Arts> resault = new List<Arts>();
            string url = baseurl + "/artworks"+ Id;
            try
            {
                HttpResponseMessage response = await Client.DeleteAsync(url);
                response.EnsureSuccessStatusCode();

                string responsestring = await response.Content.ReadAsStringAsync();
                resault = JsonSerializer.Deserialize<List<Arts>>(responsestring);
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }
            return resault;

        }
    }
}
