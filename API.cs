using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Floatly_ApiTester
{
    public partial class API
    {
        public static string ServerUrl = "https://localhost:7156/";
        public static string APIVersion = "v2";
        public static HttpClient client = new HttpClient();
        public static string CurrentTask = "";
        public static string token = "";
        public static void AddLog(string text)
        {
            if(!Directory.Exists(Path.Combine(Environment.CurrentDirectory,"Logs")))
            {
                Directory.CreateDirectory(Path.Combine(Environment.CurrentDirectory,"Logs"));
            }
            File.AppendAllText(Path.Combine(Environment.CurrentDirectory, "Logs", $"{DateTime.Now.ToString("dd-MM-yyyy")}.txt"), $"{DateTime.Now}: {text}\n");
        }
        public static async Task<bool> GetServerInfo(string taskname)
        {
            Console.WriteLine($"{taskname}");
            try
            {
                var response = await client.GetAsync(ServerUrl + "api/info");
                var content = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"{taskname} Success!\n{content}\n\n");
                    AddLog($"{taskname}: {content}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"{taskname} Failed!\n\n{response.StatusCode} - {content}");
                    AddLog($"Failed to get server info: {response.StatusCode} - {content}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{taskname} Exception occurred!");
                AddLog($"Exception occurred while getting server info: {ex.Message}");
                return false;
            }
        }
        public static async Task<bool> DesktopLogin(string taskname)
        {
            Console.WriteLine($"{taskname}");
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, ServerUrl + "auth/desktop/login");
                var collection = new List<KeyValuePair<string, string>>();
                collection.Add(new("username", "puput"));
                collection.Add(new("password", "123"));
                var content = new FormUrlEncodedContent(collection);
                request.Content = content;
                var response = await client.SendAsync(request);
                var contents = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"{taskname} Success!\n{contents}\n\n");
                    AddLog($"{taskname}: {contents}");
                    using var doc = JsonDocument.Parse(contents);
                    token = doc.RootElement.GetProperty("token").GetString();
                    return true;
                }
                else
                {
                    Console.WriteLine($"{taskname} Failed!\n\n{response.StatusCode} - {content}");
                    AddLog($"Failed to get server info: {response.StatusCode} - {contents}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{taskname} Exception occurred!");
                AddLog($"Exception occurred while getting server info: {ex.Message}");
                return false;
            }
        }
        public static async Task<bool> DesktopAutoLogin(string taskname)
        {
            Console.WriteLine($"{taskname}");
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, ServerUrl + "auth/desktop/autologin");
                var collection = new List<KeyValuePair<string, string>>();
                collection.Add(new("token", token));
                var content = new FormUrlEncodedContent(collection);
                request.Content = content;
                var response = await client.SendAsync(request);
                var contents = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"{taskname} Success!\n {contents}\n\n");
                    AddLog($"{taskname}: {contents}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"{taskname} Failed!\n\n{response.StatusCode} - {content}");
                    AddLog($"Failed to get server info: {response.StatusCode} - {contents}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{taskname} Exception occurred!");
                AddLog($"Exception occurred while getting server info: {ex.Message}");
                return false;
            }
        }


        public static async Task<bool> GetLibrary(string taskname,string search)
        {
            Console.WriteLine($"{taskname}");
            try
            {
                var response = await client.GetAsync(ServerUrl + "api/library/" + APIVersion + "?anycontent=" + search);
                var content = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"{taskname} Success!\n {content} \n\n");
                    AddLog($"{taskname}: {content}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"{taskname} Failed!\n\n{response.StatusCode} - {content}\n\n");
                    AddLog($"Failed to get server info: {response.StatusCode} - {content}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{taskname} Exception occurred!");
                AddLog($"Exception occurred while getting server info: {ex.Message}");
                return false;
            }
        }
        public static async Task<bool> GetArtist(string taskname, string id)
        {
            Console.WriteLine($"{taskname}");
            try
            {
                var response = await client.GetAsync(ServerUrl + "api/library/" + APIVersion + "/artist/" + id);
                var content = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"{taskname} Success!\n {content} \n\n");
                    AddLog($"{taskname}: {content}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"{taskname} Failed!\n\n{response.StatusCode} - {content}\n\n");
                    AddLog($"Failed to get server info: {response.StatusCode} - {content}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{taskname} Exception occurred!");
                AddLog($"Exception occurred while getting server info: {ex.Message}");
                return false;
            }
        }
        public static async Task<bool> GetAlbum(string taskname, string id)
        {
            Console.WriteLine($"{taskname}");
            try
            {
                var response = await client.GetAsync(ServerUrl + "api/library/" + APIVersion + "/album/" + id);
                var content = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"{taskname} Success!\n {content} \n\n");
                    AddLog($"{taskname}: {content}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"{taskname} Failed!\n\n{response.StatusCode} - {content}\n\n");
                    AddLog($"Failed to get server info: {response.StatusCode} - {content}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{taskname} Exception occurred!");
                AddLog($"Exception occurred while getting server info: {ex.Message}");
                return false;
            }
        }


        public static async Task<bool> LikeSong(string taskname)
        {
            Console.WriteLine($"{taskname}");
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, ServerUrl + "auth/desktop/autologin");
                var collection = new List<KeyValuePair<string, string>>();
                collection.Add(new("token", token));
                var content = new FormUrlEncodedContent(collection);
                request.Content = content;
                var response = await client.SendAsync(request);
                var contents = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"{taskname} Success!\n {contents}\n\n");
                    AddLog($"{taskname}: {contents}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"{taskname} Failed!\n\n{response.StatusCode} - {content}");
                    AddLog($"Failed to get server info: {response.StatusCode} - {contents}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{taskname} Exception occurred!");
                AddLog($"Exception occurred while getting server info: {ex.Message}");
                return false;
            }
        }

    }
}
