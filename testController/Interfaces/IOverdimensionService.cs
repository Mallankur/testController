using testController.TestDTO;

namespace testController.Interfaces
{
    public interface IOverdimensionService
    {
        Task<OverdimensionDefinition> CreateAsync(OverdimensionDefinition request, CancellationToken ct);
        Task<OverdimensionDefinition?> GetByIdAsync(int id, CancellationToken ct);
        Task<IEnumerable<OverdimensionDefinition>> GetAllAsync(CancellationToken ct);
        Task<OverdimensionDefinition?> UpdateAsync(int id, OverdimensionDefinition request, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);

    }
}
