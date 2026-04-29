using System.Net.Http.Headers;
using System.Text;

namespace ClinicaVitaliAPI.Middleware
{
    public class AutenticacionBasicaMiddleware
    {
        private readonly RequestDelegate _siguiente;

        // usuario y contraseña 
        private const string USUARIO = "adminale";
        private const string CONTRASENA = "ale123";

        public AutenticacionBasicaMiddleware(RequestDelegate siguiente)
        {
            _siguiente = siguiente;
        }

        public async Task InvokeAsync(HttpContext contexto)
        {
            // dejamos pasar Swagger sin autenticación
            if (contexto.Request.Path.StartsWithSegments("/swagger"))
            {
                await _siguiente(contexto);
                return;
            }

            if (!contexto.Request.Headers.ContainsKey("Authorization"))
            {
                contexto.Response.StatusCode = 401;
                contexto.Response.Headers["WWW-Authenticate"] = "Basic";
                await contexto.Response.WriteAsync("Se requiere autenticación");
                return;
            }

            try
            {
                var headerAuth = AuthenticationHeaderValue.Parse(contexto.Request.Headers["Authorization"]);
                var credencialesBytes = Convert.FromBase64String(headerAuth.Parameter ?? "");
                var credenciales = Encoding.UTF8.GetString(credencialesBytes).Split(':', 2);

                var usuarioIngresado = credenciales[0];
                var contrasenaIngresada = credenciales[1];

                if (usuarioIngresado != USUARIO || contrasenaIngresada != CONTRASENA)
                {
                    contexto.Response.StatusCode = 401;
                    await contexto.Response.WriteAsync("Usuario o contraseña incorrectos");
                    return;
                }
            }
            catch
            {
                contexto.Response.StatusCode = 401;
                await contexto.Response.WriteAsync("Header de autorización inválido");
                return;
            }

            await _siguiente(contexto);
        }
    }
}