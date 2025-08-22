using Grpc.Net.Client;
using GrpcCalculatorClient;
class Program
{
  static async Task Main(string[] args)
  {
      using var channel = GrpcChannel.ForAddress("http://localhost:5098");
      var client = new Calculator.CalculatorClient(channel);
      var reply = await client.AddAsync(
        new CalculatorRequest { A = 5, B = 3}
      );

      Console.WriteLine(reply);
      Console.WriteLine("press any key to exit...");
      Console.ReadKey();
  }
}


