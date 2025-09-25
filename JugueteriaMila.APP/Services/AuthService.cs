using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;

namespace JugueteriaMila.APP.Services;

public record LoginRequest(string Email, string Password);
public record LoginResponse(bool Ok, string? Nombre, string? Email, string? Rol, string? Mensaje);

public class LoginState
{
    public bool IsAuthenticated => Ok;
    public bool Ok { get; private set; }
    public string? Nombre { get; private set; }
    public string? Email { get; private set; }
    public string Rol { get; private set; } = "Invitado";
    public event Action? OnChange;

    internal void Set(LoginResponse r)
    {
        Ok = r.Ok;
        Nombre = r.Nombre;
        Email = r.Email;
        Rol = r.Rol ?? "Invitado";
        OnChange?.Invoke();
    }

    public void SignOut()
    {
        Ok = false;
        Nombre = null;
        Email = null;
        Rol = "Invitado";
        OnChange?.Invoke();
    }
}

public class AuthService(HttpClient http, LoginState state)
{
    public LoginState State => state;

    public async Task<bool> LoginAsync(string email, string password)
    {
        var res = await http.PostAsJsonAsync("api/auth/login", new LoginRequest(email, password));
        if (!res.IsSuccessStatusCode) { state.SignOut(); return false; }

        var data = await res.Content.ReadFromJsonAsync<LoginResponse>();
        if (data is null || !data.Ok) { state.SignOut(); return false; }

        state.Set(data);
        return true;
    }
}

