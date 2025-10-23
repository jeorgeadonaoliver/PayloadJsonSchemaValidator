using Microsoft.AspNetCore.Mvc;
using Payload_JsonSchema_Validator.Attributes;
using static Payload_JsonSchema_Validator.Model.TradeModel;

namespace Payload_JsonSchema_Validator.Controllers;


[ApiController]
[Route("[controller]")]
public class TradeController : ControllerBase
{
    [HttpPost(Name = "PostTrade")]
    [JsonSchema("JsonschemaFiles/existingInvestorSchema.json")]
    public IActionResult PostTrade(ExistingInvestorOnboardingModel trade)
    {
        return Ok(trade);
    }
}
