using testController.Interfaces;
using testController.TestDTO;

namespace testController.Servises
{
    public class OverWeightServises : IOverweightService
    {
        public Task<OverweightDefinition> CreateAsync(OverweightDefinition request, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<OverweightDefinition>> GetAllAsync(CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<OverweightDefinition?> GetByIdAsync(int id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<OverweightDefinition?> UpdateAsync(int id, OverweightDefinition request, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
