using testController.ControllerInputDto;
using testController.Controllers;
using testController.Interfaces;
using testController.TestDTO;

namespace testController.Servises
{
    public class DenseCargoService : IDenseCargoService
    {
      

        Task<DenseCargo> IDenseCargoService.CreateAsync(CreateDenseCargoInput request, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        Task IDenseCargoService.DeleteAsync(int id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        Task<DenseCargo?> IDenseCargoService.GetByIdAsync(int id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
