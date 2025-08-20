# MiServicioAsmx

This project is an example ASP.NET Web Service (.asmx) that demonstrates how to secure endpoints using JWT authentication with Auth0.

## Project Structure

- `exampleService.asmx` / `exampleService.asmx.cs`: Main web service endpoint and logic.
- `JwtValidator.cs`: Contains logic for validating JWT tokens.
- `Global.asax` / `Global.asax.cs`: Application-level events.
- `Web.config`: Main configuration file.
- `Models/`: (Optional) Place for data models.
- `App_Data/`: Data storage folder.
- `post-auth0.http`: Para generar el TOKEN

## Requirements

- .NET Framework 4.8.1
- Visual Studio 2019 or later

## Getting Started

1. **Clone the repository**
   ```sh
   git clone <repository-url>
   ```

2. **Open the solution**
   - Open `MiServicioAsmx.sln` in Visual Studio.

3. **Restore NuGet packages**
   - Visual Studio should restore packages automatically. If not, right-click the solution and select "Restore NuGet Packages".

4. **Configure Auth0**
   - Update `Auth0Domain` and `Audience` in [`exampleService.asmx.cs`](exampleService.asmx.cs) with your Auth0 tenant and API identifier.

5. **Run the project**
   - Press F5 or click "Start" in Visual Studio.

## Usage

- The main endpoint is `HelloWorld`, which expects a JWT token as a parameter.
- Example request:
  ```
  POST /exampleService.asmx/HelloWorld
  Content-Type: application/x-www-form-urlencoded

  token=<your-jwt-token>
  ```

## License

This project is for demonstration purposes.

````# MiServicioAsmx

This project is an example ASP.NET Web Service (.asmx) that demonstrates how to secure endpoints using JWT authentication with Auth0.

## Project Structure

- `exampleService.asmx` / `exampleService.asmx.cs`: Main web service endpoint and logic.
- `JwtValidator.cs`: Contains logic for validating JWT tokens.
- `Global.asax` / `Global.asax.cs`: Application-level events.
- `Web.config`: Main configuration file.
- `Models/`: (Optional) Place for data models.
- `App_Data/`: Data storage folder.

## Requirements

- .NET Framework 4.8.1
- Visual Studio 2019 or later

## Getting Started

1. **Clone the repository**
   ```sh
   git clone <repository-url>
   ```

2. **Open the solution**
   - Open `MiServicioAsmx.sln` in Visual Studio.

3. **Restore NuGet packages**
   - Visual Studio should restore packages automatically. If not, right-click the solution and select "Restore NuGet Packages".

4. **Configure Auth0**
   - Update `Auth0Domain` and `Audience` in [`exampleService.asmx.cs`](exampleService.asmx.cs) with your Auth0 tenant and API identifier.

5. **Run the project**
   - Press F5 or click "Start" in Visual Studio.

## Usage

- The main endpoint is `HelloWorld`, which expects a JWT token as a parameter.
- Example request:
  ```
  POST /exampleService.asmx/HelloWorld
  Content-Type: application/x-www-form-urlencoded

  token=<your-jwt-token>
  ```

## License

This project