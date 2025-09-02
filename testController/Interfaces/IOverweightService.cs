using testController.TestDTO;

namespace testController.Interfaces
{
    public interface IOverweightService
    {
        Task<OverweightDefinition> CreateAsync(OverweightDefinition request, CancellationToken ct);
        Task<OverweightDefinition?> GetByIdAsync(int id, CancellationToken ct);
        Task<IEnumerable<OverweightDefinition>> GetAllAsync(CancellationToken ct);
        Task<OverweightDefinition?> UpdateAsync(int id, OverweightDefinition request, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}

