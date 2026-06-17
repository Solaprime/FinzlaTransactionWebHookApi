using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TransactionApi.Models.DTO;
using TransactionApi.Services.Contract;
using TransactionApi.Services.Implementation;

namespace TransactionApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _service;
        private readonly ILogger<TransactionsController> _logger;

        public TransactionsController(ITransactionService service, ILogger<TransactionsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Receive(TransactionRequestDto request)
        {
            try
            {
                var result = await _service.ProcessTransactionAsync(request);

                if (!result)
                    return BadRequest(new { message = "Duplicate transaction ignored" });

                return Ok(new { message = "Processed successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception occurred--{ex}");
                return StatusCode(500, new {message ="An Internal Server Error Occured"});
            }
          
        }

    }
}
