# gRPC Calculator

This project is a gRPC-based calculator application. It consists of two main components:

1. **GrpcCalculator**: The server-side implementation of the calculator service.
2. **GrpcCalculatorClient**: The client-side application to interact with the calculator service.

## Project Structure

```plaintext
grpc-calculator.sln
GrpcCalculator/
  appsettings.Development.json
  appsettings.json
  GrpcCalculator.csproj
  Program.cs
  Protos/
    calculator.proto
  Services/
    CalculatorService.cs
    ICalculatorService.cs
GrpcCalculatorClient/
  GrpcCalculatorClient.csproj
  Program.cs
  Protos/
    calculator.proto
```

### Key Directories and Files

- **GrpcCalculator**: Contains the server-side implementation of the gRPC service.
  - `Protos/calculator.proto`: The gRPC protocol buffer definition file.
  - `Services/CalculatorService.cs`: The implementation of the calculator service.
  - `Program.cs`: The entry point for the server application.

- **GrpcCalculatorClient**: Contains the client-side application to interact with the gRPC service.
  - `Protos/calculator.proto`: The gRPC protocol buffer definition file (shared with the server).
  - `Program.cs`: The entry point for the client application.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (version 8.0 or later)
- gRPC tools for .NET (included in the .NET SDK)

## Building the Project

To build the project, run the following command in the root directory:

```bash
msbuild grpc-calculator.sln /property:GenerateFullPaths=true /t:build /consoleloggerparameters:NoSummary
```

Alternatively, you can use the build task in Visual Studio Code.

## Running the Server

Navigate to the `GrpcCalculator` directory and run the server:

```bash
cd GrpcCalculator
dotnet run
```

## Running the Client

Navigate to the `GrpcCalculatorClient` directory and run the client:

```bash
cd GrpcCalculatorClient
dotnet run
```

## Protocol Buffers

The `calculator.proto` file defines the gRPC service and messages. It is shared between the server and client to ensure compatibility.

## License

This project is licensed under the MIT License. See the LICENSE file for details.
