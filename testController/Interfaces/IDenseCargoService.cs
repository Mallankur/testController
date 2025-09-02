using testController.ControllerInputDto;
using testController.TestDTO;

namespace testController.Interfaces
{
    public interface IDenseCargoService
    {
        Task<DenseCargo> CreateAsync(CreateDenseCargoInput request, CancellationToken ct);
        Task<DenseCargo?> GetByIdAsync(int id, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct); 
    }
}
