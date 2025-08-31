using Microsoft.AspNetCore.Mvc;
using PayrollTaxCalculator.Application.UseCases.CalculateIncomeTax;

namespace PayrollTaxCalculator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class IncomeTaxController : ControllerBase
{
    private readonly ICalculateIncomeTaxUseCase _calculateIncomeTaxUseCase;

    public IncomeTaxController(ICalculateIncomeTaxUseCase calculateIncomeTaxUseCase)
    {
        _calculateIncomeTaxUseCase = calculateIncomeTaxUseCase ?? throw new ArgumentNullException(nameof(calculateIncomeTaxUseCase));
    }

    [HttpPost("calculate")]
    [ProducesResponseType(typeof(CalculateIncomeTaxResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Calculate(
        [FromBody] CalculateIncomeTaxRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _calculateIncomeTaxUseCase.ExecuteAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "An error occurred",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }
}
