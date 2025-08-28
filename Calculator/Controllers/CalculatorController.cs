using Calculator.Models;
using Calculator.Services;
using Microsoft.AspNetCore.Mvc;

namespace Calculator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalculatorController : ControllerBase
    {
        private readonly ICalculatorService _calculatorService;

        public CalculatorController(ICalculatorService calculatorService, ILogger<CalculatorController> logger)
        {
            _calculatorService = calculatorService;
        }

        [HttpPost("calculate")]
        public ActionResult<CalculationResult> Calculate([FromBody] CalculationRequest request)
        {
            try
            {
                if (!_calculatorService.IsValidOperation(request.Operation))
                {
                    return BadRequest(new CalculationResult
                    {
                        Success = false,
                        ErrorMessage = "Invalid operation.",
                        Operation = request.Operation,
                        FirstInput = request.FirstInput,
                        SecondInput = request.SecondInput
                    });
                }

                double result;
                string operation = request.Operation.ToLower();

                switch (operation)
                {
                    case "add":
                        result = _calculatorService.Add(request.FirstInput, request.SecondInput);
                        break;
                    case "subtract":
                        result = _calculatorService.Subtract(request.FirstInput, request.SecondInput);
                        break;
                    case "multiply":
                        result = _calculatorService.Multiply(request.FirstInput, request.SecondInput);
                        break;
                    case "divide":
                        result = _calculatorService.Divide(request.FirstInput, request.SecondInput);
                        break;
                    default:
                        throw new InvalidOperationException("Unsupported operation");
                }

                return Ok(new CalculationResult
                {
                    Result = result,
                    Success = true,
                    Operation = request.Operation,
                    FirstInput = request.FirstInput,
                    SecondInput = request.SecondInput
                });
            }
            catch (DivideByZeroException ex)
            {
                return BadRequest(new CalculationResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    Operation = request.Operation,
                    FirstInput = request.FirstInput,
                    SecondInput = request.SecondInput
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CalculationResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    Operation = request.Operation,
                    FirstInput = request.FirstInput,
                    SecondInput = request.SecondInput
                });
            }
        }

        [HttpPost("scientific")]
        public ActionResult<CalculationResult> ScientificCalculation([FromBody] ScientificCalculationRequest request)
        {
            try
            {

                double result;
                string scientificOperation = request.Operation.ToLower();

                switch (scientificOperation)
                {
                    case "sqrt":
                        result = _calculatorService.SquareRoot(request.Input);
                        break;
                    case "square":
                        result = _calculatorService.Square(request.Input);
                        break;
                    case "sin":
                        result = _calculatorService.Sine(request.Input);
                        break;
                    case "cos":
                        result = _calculatorService.Cosine(request.Input);
                        break;
                    case "tan":
                        result = _calculatorService.Tangent(request.Input);
                        break;
                    case "log":
                        result = _calculatorService.Logarithm(request.Input);
                        break;
                    case "ln":
                        result = _calculatorService.NaturalLogarithm(request.Input);
                        break;
                    default:
                        throw new InvalidOperationException("Something went wrong :/");
                }

                return Ok(new CalculationResult
                {
                    Result = result,
                    Success = true,
                    Operation = request.Operation,
                    FirstInput = request.Input,
                    SecondInput = 0
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new CalculationResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    Operation = request.Operation,
                    FirstInput = request.Input,
                    SecondInput = 0
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CalculationResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    Operation = request.Operation,
                    FirstInput = request.Input,
                    SecondInput = 0
                });
            }
        }
    }
}