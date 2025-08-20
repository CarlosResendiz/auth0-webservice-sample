using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace MiServicioAsmx
{
    /// <summary>
    /// Descripción breve de exampleService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    // [System.Web.Script.Services.ScriptService]
    public class exampleService : System.Web.Services.WebService
    {
        private const string Auth0Domain = "dev-83gwie440uvnyuuj.us.auth0.com";
        private const string Audience = "https://comed-api/";

        [WebMethod]
        public string HelloWorld(string token)
        {

            try
            {
                var principal = JwtValidator.ValidateToken(token, Auth0Domain, Audience);
                return $"Hola {principal.Identity.Name}, estás autenticado!";
            }
            catch (Exception ex)
            {
                return "Token inválido: " + ex.Message;
            }
        }

        [WebMethod]
        public int Sumar(string token, int a, int b)
        {
            var principal = JwtValidator.ValidateToken(token, Auth0Domain, Audience);

            if (principal == null)
                throw new UnauthorizedAccessException("Token inválido");

            return a + b;   
        }
    }
}
