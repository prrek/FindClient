using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using FluentAssertions;

namespace FindClient.Tests.IntegrationTests;

public class AuthTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AuthTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
        // Синхронно запускаем настройку (логин) перед тестами
        SetupAsync().GetAwaiter().GetResult();
    }

    private async Task SetupAsync()
    {
        var registerPayload = new { username = "test_user_new", password = "SecurePass123!" };
        await _client.PostAsync("/api/Auth/register",
            new StringContent(JsonSerializer.Serialize(registerPayload), Encoding.UTF8, "application/json"));

        var loginPayload = new { username = "test_user_new", password = "SecurePass123!" };
        var response = await _client.PostAsync("/api/Auth/login",
            new StringContent(JsonSerializer.Serialize(loginPayload), Encoding.UTF8, "application/json"));

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        // Ищем токен в ответе (обычно поле "token" или "accessToken")
        if (doc.RootElement.TryGetProperty("token", out var tokenElement))
        {
            _client.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", tokenElement.GetString());
        }
    }

    [Fact]
    public async Task Login_ValidUser_ReturnsOk()
    {
        // Проверяем доступ к защищенному эндпоинту
        var response = await _client.GetAsync("/api/Tasks");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
