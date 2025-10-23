using System;
using System.Threading.Tasks;
using System.Web.Mvc;
using GestionAdministracionWeb.Models;
using GestionAdministracionWeb.Utility;
using Newtonsoft.Json;
using System.Web;
using System.Configuration;

namespace GestionAdministracionWeb.Controllers
{
    public class ExternalApiController : Controller
    {
        private readonly ExternalPasswordChangeService _passwordService;

        public ExternalApiController()
        {
            _passwordService = new ExternalPasswordChangeService();
        }

        [HttpPost]
        public async Task<JsonResult> RequestPasswordChange(ExternalPasswordChangeRequest request)
        {
            try
            {
                // Log de la solicitud
                System.Diagnostics.Debug.WriteLine($"Solicitud de cambio de clave externa: {JsonConvert.SerializeObject(request)}");

                // Validar API Key
                var origin = Request.Headers["Origin"] ?? Request.UrlReferrer?.Host;
                if (!_passwordService.ValidateApiKey(request.ApiKey, origin))
                {
                    return Json(new ExternalApiResponse
                    {
                        Success = false,
                        Message = "API Key inválida o origen no autorizado"
                    });
                }

                // Validar datos mínimos
                if (string.IsNullOrEmpty(request.UserEmail))
                {
                    return Json(new ExternalApiResponse
                    {
                        Success = false,
                        Message = "Email del usuario es requerido"
                    });
                }

                if (string.IsNullOrEmpty(request.OriginSystem))
                {
                    return Json(new ExternalApiResponse
                    {
                        Success = false,
                        Message = "Sistema de origen es requerido"
                    });
                }

                // Generar token seguro
                var token = _passwordService.GenerateSecureToken(request);
                if (string.IsNullOrEmpty(token))
                {
                    return Json(new ExternalApiResponse
                    {
                        Success = false,
                        Message = "Error generando token de seguridad"
                    });
                }

                // Construir URL de cambio de clave
                var baseUrl = Request.Url.GetLeftPart(UriPartial.Authority);
                var changePasswordUrl = $"{baseUrl}/ExternalPasswordChange/ChangePassword?token={token}";

                var expirationMinutes = int.Parse(ConfigurationManager.AppSettings["TokenExpirationMinutes"] ?? "1440"); // 24 horas por defecto

                return Json(new ExternalApiResponse
                {
                    Success = true,
                    Message = "Token generado exitosamente",
                    ChangePasswordUrl = changePasswordUrl,
                    Token = token,
                    ExpiresAt = DateTime.Now.AddMinutes(expirationMinutes),
                    RequestId = request.RequestId
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en RequestPasswordChange: {ex.Message}");
                return Json(new ExternalApiResponse
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        [HttpGet]
        public JsonResult ValidateToken(string token)
        {
            try
            {
                var tokenData = _passwordService.ValidateToken(token);
                
                if (tokenData == null)
                {
                    return Json(new ExternalApiResponse
                    {
                        Success = false,
                        Message = "Token inválido o expirado"
                    }, JsonRequestBehavior.AllowGet);
                }

                return Json(new ExternalApiResponse
                {
                    Success = true,
                    Message = "Token válido",
                    ExpiresAt = tokenData.ExpiresAt
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ValidateToken: {ex.Message}");
                return Json(new ExternalApiResponse
                {
                    Success = false,
                    Message = "Error validando token"
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetApiStatus()
        {
            try
            {
                var isEnabled = bool.Parse(ConfigurationManager.AppSettings["ExternalApiEnabled"] ?? "false");
                var allowedOrigins = ConfigurationManager.AppSettings["AllowedOrigins"];
                
                return Json(new
                {
                    Success = true,
                    ApiEnabled = isEnabled,
                    AllowedOrigins = allowedOrigins?.Split(','),
                    ServerTime = DateTime.Now,
                    Version = "1.0"
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en GetApiStatus: {ex.Message}");
                return Json(new
                {
                    Success = false,
                    Message = "Error obteniendo estado de la API"
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // Método para que otras aplicaciones puedan probar la conectividad
        [HttpGet]
        public JsonResult Ping()
        {
            return Json(new
            {
                Success = true,
                Message = "API Externa funcionando correctamente",
                Timestamp = DateTime.Now,
                Server = Environment.MachineName
            }, JsonRequestBehavior.AllowGet);
        }
    }
}