using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JugueteriaMila.APP.Models;

namespace JugueteriaMila.APP.Services;

public class JuguetesService(ApiClient api)
{
    private const string BaseUrl = "api/juguetes";

    public Task<List<Juguete>?> GetAll() => api.GetAsync<List<Juguete>>(BaseUrl);
    public Task<Juguete?> Get(int id) => api.GetAsync<Juguete>($"{BaseUrl}/{id}");
    public Task<Juguete?> Create(Juguete j) => api.PostAsync<Juguete, Juguete>(BaseUrl, j);
    public Task<bool> Update(Juguete j) => api.PutAsync($"{BaseUrl}/{j.Id}", j);
    public Task<bool> Delete(int id) => api.DeleteAsync($"{BaseUrl}/{id}");
}

