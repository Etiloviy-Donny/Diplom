using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CourseProject.Shared.DTOs.Auth;
using CourseProject.Shared.DTOs.Requests;
using CourseProject.Shared.DTOs.Users;

namespace CourseProject.Services
{
    public class ApiClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ApiClient(string baseUrl)
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public string Token { get; private set; }

        public void SetToken(string token)
        {
            Token = token;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        // ========== Аутентификация ==========

        public async Task<AuthResponseDto> LoginAsync(string login, string password)
        {
            var loginDto = new LoginDto
            {
                Login = login,
                Password = password
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginDto, _jsonOptions),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync("/api/Auth/login", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка авторизации: {error}");
            }

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>(_jsonOptions);
            SetToken(result.Token);
            return result;
        }

        public async Task RegisterAsync(string login, string password, string confirmPassword,
            string surname, string name, string patronymic, string phone)
        {
            var registerDto = new RegisterDto
            {
                Login = login,
                Password = password,
                ConfirmPassword = confirmPassword,
                Surname = surname,
                Name = name,
                Patronymic = patronymic,
                Phone = phone
            };

            var content = new StringContent(
                JsonSerializer.Serialize(registerDto, _jsonOptions),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync("/api/Auth/register", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка регистрации: {error}");
            }
        }

        // ========== Заявки ==========

        public async Task<List<RequestResponseDto>> GetRequestsAsync()
        {
            var response = await _httpClient.GetAsync("/api/Requests");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<RequestResponseDto>>(_jsonOptions);
        }

        public async Task<RequestResponseDto> GetRequestByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"/api/Requests/{id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<RequestResponseDto>(_jsonOptions);
        }

        public async Task<RequestResponseDto> CreateRequestAsync(CreateRequestDto dto)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(dto, _jsonOptions),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync("/api/Requests", content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<RequestResponseDto>(_jsonOptions);
        }
        public async Task<List<MasterDto>> GetMastersAsync()
        {
            var response = await _httpClient.GetAsync("/api/Users/masters");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<MasterDto>>(_jsonOptions);
        }

        public async Task<List<RoleDto>> GetRolesAsync()
        {
            var response = await _httpClient.GetAsync("/api/Users/roles");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<RoleDto>>(_jsonOptions);
        }

        public async Task<RequestResponseDto> UpdateRequestAsync(int id, UpdateRequestDto dto)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(dto, _jsonOptions),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PutAsync($"/api/Requests/{id}", content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<RequestResponseDto>(_jsonOptions);
        }

        public async Task DeleteRequestAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"/api/Requests/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<RequestResponseDto>> SearchRequestsAsync(string query, string searchBy = "all")
        {
            var searchDto = new SearchRequestDto
            {
                Query = query,
                SearchBy = searchBy
            };

            var content = new StringContent(
                JsonSerializer.Serialize(searchDto, _jsonOptions),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync("/api/Requests/search", content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<RequestResponseDto>>(_jsonOptions);
        }

        public async Task<byte[]> ExportToExcelAsync()
        {
            var response = await _httpClient.GetAsync("/api/Export/excel");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<byte[]> ExportToCsvAsync()
        {
            var response = await _httpClient.GetAsync("/api/Export/csv");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<ImportResultDto> ImportFromExcelAsync(string filePath)
        {
            using (var form = new MultipartFormDataContent())
            {
                var fileBytes = System.IO.File.ReadAllBytes(filePath);
                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                form.Add(fileContent, "file", System.IO.Path.GetFileName(filePath));

                var response = await _httpClient.PostAsync("/api/Import/excel", form);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<ImportResultDto>(_jsonOptions);
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}