using Grpc.Core;
using GrpcCalculator;
namespace Services;

public class CalculatorService : Calculator.CalculatorBase
{
  private readonly ILogger<CalculatorService> _logger;

  public CalculatorService(ILogger<CalculatorService> logger)
  {
    _logger = logger;
  }

  public override Task<CalculatorResponse> Add(CalculatorRequest request, ServerCallContext context)
  {
    _logger.LogInformation("Adding {A} + {B}", request.A, request.B);

    var result = request.A + request.B;

    return Task.FromResult(new CalculatorResponse 
    {
      Result = result,
      Operation = "Addition",
      Expression = $"{request.A} + {request.B}",
      Success = true
    });
  }

  public override Task<CalculatorResponse> Subtract(CalculatorRequest request, ServerCallContext context)
  {
    _logger.LogInformation("Subtracting {A} - {B}", request.A, request.B);

    var result = request.A - request.B;

    return Task.FromResult(new CalculatorResponse
    {
      Result = result,
      Operation = "Subtraction",
      Expression = $"{request.A} - {request.B}",
      Success = true
    });
  }

  public override Task<CalculatorResponse> Multiply(CalculatorRequest request, ServerCallContext context)
  {
    _logger.LogInformation("Multiplying {A} x {B}", request.A, request.B);

    var result = request.A * request.B;

    return Task.FromResult(new CalculatorResponse
    {
      Result = result,
      Operation = "Multiplication",
      Expression = $"{request.A} x {request.B}",
      Success = true
    });
  }

  public override Task<CalculatorResponse> Divide(CalculatorRequest request, ServerCallContext context)
  {
    _logger.LogInformation("Dividing {A} / {B}", request.A, request.B);

    if (request.B == 0) {
      return Task.FromResult(new CalculatorResponse 
      {
        Success = false,
        ErrorMessage = "Cannot divide by zero.",
        Operation = "Division",
        Expression = $"{request.A} / {request.B}"
      });
    }

    var result = request.A / request.B;

    return Task.FromResult(new CalculatorResponse
    {
      Result = result,
      Operation = "Division",
      Expression = $"{request.A} / {request.B}",
      Success = true
    });
  }

  public override Task<CalculatorResponse> Power(PowerRequest request, ServerCallContext context)
  {
    _logger.LogInformation("Calculating {base} ^ {exponent}", request.BaseNumber, request.Exponent);

    var result = Math.Pow(request.BaseNumber, request.Exponent);

    return Task.FromResult(new CalculatorResponse{
      Result = result,
      Operation = "Power",
      Expression = $"{request.BaseNumber} ^ {request.Exponent}",
      Success = true
    });
  }

  public override Task<CalculatorResponse> SquareRoot(SquareRootRequest request, ServerCallContext context)
  {
    _logger.LogInformation("Calculating sqrt({number})", request.Number);

    if (request.Number < 0) {
      return Task.FromResult(new CalculatorResponse
      {
        Success = false,
        ErrorMessage = "Cannot calculate square root of negative number",
        Operation = "Square Root",
        Expression = $"sqrt({request.Number})"
      });
    }


    var result = Math.Sqrt(request.Number);

    return Task.FromResult(new CalculatorResponse{
      Result = result,
      Operation = "SquareRoot",
      Expression = $"sqrt({request.Number})",
      Success = true
    });
  }
}