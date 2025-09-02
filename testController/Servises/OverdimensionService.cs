using testController.Interfaces;
using testController.TestDTO;

namespace testController.Servises
{
    public class OverdimensionService : IOverdimensionService
    {
        public Task<OverdimensionDefinition> CreateAsync(OverdimensionDefinition request, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<OverdimensionDefinition>> GetAllAsync(CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<OverdimensionDefinition?> GetByIdAsync(int id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<OverdimensionDefinition?> UpdateAsync(int id, OverdimensionDefinition request, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
