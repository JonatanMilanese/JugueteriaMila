using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;

namespace JugueteriaMila.APP.Services;

public class ApiClient(HttpClient http)
{
    public Task<T?> GetAsync<T>(string url) => http.GetFromJsonAsync<T>(url);

    public async Task<TRes?> PostAsync<TReq, TRes>(string url, TReq body)
    {
        var res = await http.PostAsJsonAsync(url, body);
        if (!res.IsSuccessStatusCode) return default;
        return await res.Content.ReadFromJsonAsync<TRes>();
    }

    public async Task<bool> PostAsync<TReq>(string url, TReq body)
    {
        var res = await http.PostAsJsonAsync(url, body);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> PutAsync<TReq>(string url, TReq body)
    {
        var res = await http.PutAsJsonAsync(url, body);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(string url)
    {
        var res = await http.DeleteAsync(url);
        return res.IsSuccessStatusCode;
    }
}
