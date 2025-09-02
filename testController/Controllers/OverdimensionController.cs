using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using testController.Interfaces;
using testController.TestDTO;

namespace testController.Controllers
{
    [Route("api/overdimension/maintains")]
    [ApiController]
    public class OverdimensionController : ControllerBase
    {
        private readonly IOverdimensionService _service;
        private readonly ILogger<OverdimensionController> _logger;

        public OverdimensionController(IOverdimensionService service, ILogger<OverdimensionController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // CREATE
        [HttpPost]
        [ProducesResponseType(typeof(OverdimensionDefinition), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateAsync([FromBody] OverdimensionDefinition request, CancellationToken ct)
        {
            _logger.LogInformation("POST Overdimension payload: {Payload}", JsonConvert.SerializeObject(request));
            var result = await _service.CreateAsync(request, ct);
            return Created($"/api/overdimension/maintains/{result.Id}", result);
        }

        // READ ALL
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<OverdimensionDefinition>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync(CancellationToken ct)
        {
            _logger.LogInformation("GET All Overdimension records");
            var results = await _service.GetAllAsync(ct);
            return Ok(results);
        }

        // READ BY ID
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(OverdimensionDefinition), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByIdAsync(int id, CancellationToken ct)
        {
            _logger.LogInformation("GET Overdimension by id: {Id}", id);
            var result = await _service.GetByIdAsync(id, ct);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // UPDATE
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(OverdimensionDefinition), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] OverdimensionDefinition request, CancellationToken ct)
        {
            _logger.LogInformation("PUT Overdimension id: {Id} payload: {Payload}", id, JsonConvert.SerializeObject(request));
            var result = await _service.UpdateAsync(id, request, ct);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // DELETE
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteAsync(int id, CancellationToken ct)
        {
            _logger.LogInformation("DELETE Overdimension by id: {Id}", id);
            var deleted = await _service.DeleteAsync(id, ct);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
