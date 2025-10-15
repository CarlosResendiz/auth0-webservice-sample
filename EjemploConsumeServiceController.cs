//ESTE CÓDIGO ES SOLO UN EJEMPLO DE CÓMO CONSUMIR UN SERVICIO ASMX DESDE UN CONTROLADOR EN ASP.NET CORE.
// NO ES RECOMENDABLE USAR SERVICIOS ASMX EN NUEVOS DESARROLLOS, SE RECOMIENDA USAR WCF O SERVICIOS RESTFUL.
// ESTE CÓDIGO NO DEBE USARSE EN PRODUCCIÓN, ES SOLO PARA FINES EDUCATIVOS.
// ESTE CONTROLADOR ASUME QUE EL SERVICIO ASMX ESTÁ CONFIGURADO PARA ACEPTAR TOKENS JWT PARA AUTENTICACIÓN Y AUTORIZACIÓN.
// ESTE CÓDIGO REQUIERE QUE EL PROYECTO TENGA CONFIGURADO EL CLIENTE HTTP Y LA AUTENTICACIÓN JWT.
// ESTE CÓDIGO NO CORRE AQUÍ, ES SOLO UN EJEMPLO DE CÓMO PODRÍA SER IMPLEMENTADO.


//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System.Net.Http.Headers;

//[ApiController]
//[Route("api/[controller]")]
//public class EjemploConsumeServiceController : ControllerBase
//{
//    private readonly HttpClient _httpClient;

//    public EjemploConsumeServiceController(HttpClient httpClient)
//    {
//        _httpClient = httpClient;
//    }

//    [HttpGet("sumar")]
//    [Authorize] // Asegura que el token exista
//    public async Task<IActionResult> Sumar(int a, int b)
//    {
//        // 1️⃣ Obtener el token del request actual
//        var authHeader = Request.Headers["Authorization"].ToString();
//        var token = authHeader?.Replace("Bearer ", "");

//        if (string.IsNullOrEmpty(token))
//            return Unauthorized("No se encontró el token.");

//        // 2️⃣ Llamar al servicio ASMX con el token como parámetro
//        var url = $"http://localhost:12345/ServicioEjemplo.asmx/Sumar";

//        var parameters = new Dictionary<string, string>
//        {
//            { "token", token },
//            { "a", a.ToString() },
//            { "b", b.ToString() }
//        };

//        var content = new FormUrlEncodedContent(parameters);
//        var response = await _httpClient.PostAsync(url, content);

//        if (!response.IsSuccessStatusCode)
//            return StatusCode((int)response.StatusCode, "Error al llamar al servicio ASMX");

//        var result = await response.Content.ReadAsStringAsync();

//        return Ok(result);
//    }
//}
