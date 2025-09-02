using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using testController.Interfaces;
using testController.TestDTO;

namespace testController.Controllers
{
    [Route("api/overweight/maintains")]
    [ApiController]
    public class OverweightController : ControllerBase
    {
        private readonly IOverweightService _service;
        private readonly ILogger<OverweightController> _logger;

        public OverweightController(IOverweightService service, ILogger<OverweightController> logger)
        {
            _service = service;
            _logger = logger;
        }
        // CREATE
        [HttpPost]
        [ProducesResponseType(typeof(OverweightDefinition), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateAsync([FromBody] OverweightDefinition request, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for Overweight payload: {Payload}", JsonConvert.SerializeObject(request));
                return BadRequest(ModelState);
            }

            try
            {
                _logger.LogInformation("POST Overweight payload: {Payload}", JsonConvert.SerializeObject(request));
                var result = await _service.CreateAsync(request, ct);
                return Created($"/api/overweight/maintains/{result.Id}", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating OverweightDefinition");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        // READ ALL
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<OverweightDefinition>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAsync(CancellationToken ct)
        {
            _logger.LogInformation("GET All Overweight records");
            var results = await _service.GetAllAsync(ct);
            return Ok(results);
        }

        // READ BY ID
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(OverweightDefinition), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByIdAsync(int id, CancellationToken ct)
        {
            _logger.LogInformation("GET Overweight by id: {Id}", id);
            var result = await _service.GetByIdAsync(id, ct);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        // UPDATE
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(OverweightDefinition), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] OverweightDefinition request, CancellationToken ct)
        {
            _logger.LogInformation("PUT Overweight id: {Id} payload: {Payload}", id, JsonConvert.SerializeObject(request));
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
            _logger.LogInformation("DELETE Overweight by id: {Id}", id);
            var deleted = await _service.DeleteAsync(id, ct);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}


    

