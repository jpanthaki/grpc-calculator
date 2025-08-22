using GrpcCalculator;
namespace Services;

public interface ICalculatorService
{
    Task<CalculatorResponse> Add(CalculatorRequest request);
    Task<CalculatorResponse> Subtract(CalculatorRequest request);
    Task<CalculatorResponse> Multiply(CalculatorRequest request);
    Task<CalculatorResponse> Divide(CalculatorRequest request);
    Task<CalculatorResponse> Power(PowerRequest request);
    Task<CalculatorResponse> SquareRoot(SquareRootRequest request);
}