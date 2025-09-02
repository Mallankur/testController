using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using testController.ControllerInputDto;
using testController.Interfaces;

namespace testController.Controllers
{
    [Route("api/DenseCargo/Maintains")]
    [ApiController]
    public class DenseCargoController : ControllerBase
    {
        private readonly IDenseCargoService _service;
        private readonly ILogger<DenseCargoController> _logger;

        public DenseCargoController(IDenseCargoService service, ILogger<DenseCargoController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(typeof(TestDTO.DenseCargo), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateAsync([FromBody] CreateDenseCargoInput request, CancellationToken ct)
        {
            _logger.LogInformation("POST DenseCargo payload: {Payload}", JsonConvert.SerializeObject(request));
            var result = await _service.CreateAsync(request, ct);
            return Created($"/v1/densecargo/{result.Id}", result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TestDTO.DenseCargo), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByIdAsync(int id, CancellationToken ct)
        {
            _logger.LogInformation("GET DenseCargo by id: {Id}", id);
            var result = await _service.GetByIdAsync(id, ct);
            if (result is null)
                return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteAsync(int id, CancellationToken ct)
        {
            _logger.LogInformation("DELETE DenseCargo by id: {Id}", id);
            var result = await _service.GetByIdAsync(id, ct);
            if (result is null)
                return NotFound();

            await _service.DeleteAsync(id, ct);
            return NoContent();
        }
    }
   
}

