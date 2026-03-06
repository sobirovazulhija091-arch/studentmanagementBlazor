using System;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using BlazorWasm.Entities;
using BlazorWasm.Services;


public class GroupApi: IGroupApi
{
    private readonly HttpClient _http;

    public GroupApi(HttpClient http) => _http = http;

    public async Task<List<GroupDto>> GetAllAsync(CancellationToken ct = default)
    {
        var resp = await _http.GetFromJsonAsync<ApiResponse<List<GroupDto>>>("api/Group", ct);

        return resp?.Data ?? new List<GroupDto>();
    }
}