using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class ItemService : IItemService, IDisposable
{
    private readonly HttpClient _http;
    private readonly string _baseUrl = "https://68cc031c716562cf5076050f.mockapi.io/api/v1/Items";

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ItemService(HttpClient? httpClient = null)
    {
        _http = httpClient ?? new HttpClient();
    }

    public async Task<List<Item>> GetAllAsync()
    {
        var response = await _http.GetAsync(_baseUrl);
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<Item>>(content, _jsonOptions)!;
    }

    public async Task<Item?> GetByIdAsync(string id)
    {
        var response = await _http.GetAsync($"{_baseUrl}/{id}");
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Item>(content, _jsonOptions);
        }
        return null;
    }

    public async Task<Item> CreateAsync(Item novoItem)
    {
        var json = JsonSerializer.Serialize(novoItem, _jsonOptions);
        var response = await _http.PostAsync(_baseUrl, new StringContent(json, Encoding.UTF8, "application/json"));
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Item>(content, _jsonOptions)!;
    }

    public async Task<Item> UpdateAsync(string id, Item itemAtualizado)
    {
        var json = JsonSerializer.Serialize(itemAtualizado, _jsonOptions);
        var response = await _http.PutAsync($"{_baseUrl}/{id}", new StringContent(json, Encoding.UTF8, "application/json"));
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Item>(content, _jsonOptions)!;
    }

    public async Task DeleteAsync(string id)
    {
        var response = await _http.DeleteAsync($"{_baseUrl}/{id}");
        response.EnsureSuccessStatusCode();
    }

    public void Dispose()
    {
        _http.Dispose();
    }
}
