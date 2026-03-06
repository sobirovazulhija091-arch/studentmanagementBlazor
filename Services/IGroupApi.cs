using BlazorWasm.Entities;

namespace BlazorWasm.Services;

public interface IGroupApi
{
    Task<List<GroupDto>> GetAllAsync(CancellationToken ct = default);
}
