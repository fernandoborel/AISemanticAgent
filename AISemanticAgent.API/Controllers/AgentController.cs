using AISemanticAgent.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AISemanticAgent.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AgentController(AgentService agentService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> PostAsync([FromBody] AgentRequest request)
    {
        var response = await agentService.Execute(request.message);
        return Ok(new { response });
    }
}

public record AgentRequest(
        string message
    );