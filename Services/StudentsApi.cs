using System;
using System.Net.Http.Json;
using System.Text.Json;

using BlazorWasm.Entities;
using BlazorWasm.Services;

namespace blazor_wasm.Services;

public class StudentsApi: IStudentsApi
{
    private readonly HttpClient _http;

    public StudentsApi(HttpClient http) => _http = http;

    public async Task<List<StudentDto>> GetAllAsync(CancellationToken ct = default)
    {
        var resp = await _http.GetFromJsonAsync<ApiResponse<List<StudentDto>>>("api/Student", ct);

        return resp?.Data ?? new List<StudentDto>();
    }

    public async Task<StudentDto> CreateAsync(CreateStudentRequest req, CancellationToken ct = default)
    {
        var res = await _http.PostAsJsonAsync("api/Student", req, ct);
        var body = await res.Content.ReadAsStringAsync(ct);

        if (!res.IsSuccessStatusCode)
        {
            throw new Exception(string.IsNullOrWhiteSpace(body)
                ? $"Create failed: {(int)res.StatusCode} {res.ReasonPhrase}"
                : body);
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            return new StudentDto();
        }

        var wrapped = JsonSerializer.Deserialize<ApiResponse<StudentDto>>(body, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (wrapped?.Data is not null)
        {
            return wrapped.Data;
        }

        var student = JsonSerializer.Deserialize<StudentDto>(body, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return student ?? new StudentDto();
    }

    public async Task<StudentDto?> GetByIdAsync(int id, CancellationToken ct = default)
{
    try
    {
       var resp = await _http.GetFromJsonAsync<ApiResponse<StudentDto>>($"api/Student/studentid?studentid={id}", ct);
        return resp?.Data;
    }
    catch (HttpRequestException ex)
    {
        throw new Exception($"Failed to get student by id {id}: {ex.Message}", ex);
    }
    catch (JsonException ex)
    {
        throw new Exception($"Invalid response while getting student by id {id}: {ex.Message}", ex);
    }
}    public async Task UpdateAsync(int id, UpdateStudentRequest req, CancellationToken ct = default)
    {
        var res = await _http.PutAsJsonAsync($"api/Student/{id}", req, ct);
        var body = await res.Content.ReadAsStringAsync(ct);

        if (!res.IsSuccessStatusCode)
        {
            throw new Exception(string.IsNullOrWhiteSpace(body)
                ? $"Update failed: {(int)res.StatusCode} {res.ReasonPhrase}"
                : body);
        }
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var res = await _http.DeleteAsync($"api/Student/{id}", ct);
        var body = await res.Content.ReadAsStringAsync(ct);

        if (!res.IsSuccessStatusCode)
        {
            throw new Exception(string.IsNullOrWhiteSpace(body)
                ? $"Delete failed: {(int)res.StatusCode} {res.ReasonPhrase}"
                : body);
        }
    }
}
