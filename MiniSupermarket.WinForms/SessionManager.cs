using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public static class SessionManager
    {
        public static string JwtToken { get; set; } = string.Empty;
        public static string CurrentUsername { get; set; } = string.Empty;
        public static string CurrentFullName { get; set; } = string.Empty;
        public static string CurrentRole { get; set; } = string.Empty;
        public static int CurrentEmployeeId { get; set; } = 0;

        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentUsername = string.Empty;
            CurrentFullName = string.Empty;
            CurrentRole = string.Empty;
            CurrentEmployeeId = 0;
            ApiClientService.ClearToken();
        }
    }

    public static class ApiClientService
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7123/api/")
        };

        public static HttpClient Client => _client;

        public static void ClearToken()
        {
            _client.DefaultRequestHeaders.Authorization = null;
        }

        public static async Task<bool> LoginAsync(string username, string password)
        {
            var loginObj = new { Username = username, Password = password };
            var response = await _client.PostAsJsonAsync("auth/login", loginObj);

            if (!response.IsSuccessStatusCode)
                return false;

            var jsonString = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonString);
            var root = doc.RootElement;

            SessionManager.JwtToken = root.GetProperty("token").GetString() ?? string.Empty;
            SessionManager.CurrentRole = root.GetProperty("role").GetString() ?? string.Empty;
            SessionManager.CurrentUsername = root.TryGetProperty("username", out var u) ? (u.GetString() ?? username) : username;
            SessionManager.CurrentFullName = root.TryGetProperty("fullName", out var fn) ? (fn.GetString() ?? username) : username;
            SessionManager.CurrentEmployeeId = root.TryGetProperty("employeeId", out var eid) ? eid.GetInt32() : 0;

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

            return true;
        }

        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            using var response = await _client.SendAsync(request);

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadAsStringAsync();

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                throw new Exception("Phiên làm việc hết hạn hoặc chưa đăng nhập!");

            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }
    }
}