using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JugueteriaMila.APP.Models;

namespace JugueteriaMila.APP.Services;

public class UsuariosService(ApiClient api)
{
    private const string BaseUrl = "api/usuarios";

    public Task<List<Usuario>?> GetAll() => api.GetAsync<List<Usuario>>(BaseUrl);
    public Task<Usuario?> Get(int id) => api.GetAsync<Usuario>($"{BaseUrl}/{id}");
    public Task<Usuario?> Create(Usuario u) => api.PostAsync<Usuario, Usuario>(BaseUrl, u);
    public Task<bool> Update(Usuario u) => api.PutAsync($"{BaseUrl}/{u.Id}", u);
    public Task<bool> Delete(int id) => api.DeleteAsync($"{BaseUrl}/{id}");
}
