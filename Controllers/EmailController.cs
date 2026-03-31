using Microsoft.AspNetCore.Mvc;
using emailapi.Services;
using emailapi.Models;
namespace emailapi.Controllers
{
    [ApiController]
    [Route("api/emails")] 
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly IValidationService _validationService;
        private readonly IHistoryService _historyService;
        public EmailController(
            IEmailService emailService,
            IValidationService validationService,
            IHistoryService historyService)
        {
            _emailService = emailService;
            _validationService = validationService;
            _historyService = historyService;
        }
        [HttpPost("send")]
        [RequestSizeLimit(115_343_360)]
        public async Task<IActionResult> SendAsync(
            [FromForm] EmailRequest request,
            IFormFile? attachment){
            var validation = _validationService.ValidateAttachment(attachment);
            if (!validation.IsValid)
            {
                return StatusCode(validation.StatusCode, validation.Error);
            }
            var result = await _emailService.SendAsync(request, attachment);
            return Ok(result);
        }
        [HttpGet("history")]
        public async Task<IActionResult> GetHistoryAsync(
            [FromQuery] EmailHistoryFilter filter){
            var logs = await _historyService.GetHistoryAsync(filter);
            return Ok(logs);
        }
    }
}
