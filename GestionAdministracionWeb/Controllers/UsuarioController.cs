using GestionAdministracionWeb.Models;
using GestionAdministracionWeb.Utility;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GestionAdministracionWeb.Controllers
{
    public class UsuarioController : BaseController
    {
        List<Object> myModel = new List<object>();

        // GET: Usuario
        [HttpGet]
        public async Task<ActionResult> Index()
        {


            var httpClient = new HttpClient();
            var json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Usuario);
            List<Account_Usuario> usuarioList = JsonConvert.DeserializeObject<List<Account_Usuario>>(json);

            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Perfil);
            List<Account_Perfil> perfilList = JsonConvert.DeserializeObject<List<Account_Perfil>>(json);

            json = await httpClient.GetStringAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Gen_Area);
            List<Gen_Area> areaList = JsonConvert.DeserializeObject<List<Gen_Area>>(json);


            Account_Usuario userEdit = new Account_Usuario();
            Account_Usuario userNew = new Account_Usuario();

            myModel.Add(usuarioList);
            myModel.Add(userEdit);
            myModel.Add(userNew);
            myModel.Add(perfilList);
            myModel.Add(areaList);

            ViewBag.Message2 = "USUARIOS";
            return View(myModel);

        }

        [HttpPost]
        public async Task<ActionResult> IngresaModifica(Account_Usuario usuarioEdit, Account_Usuario usuarioNew)
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response;
            Account_Usuario usuarioEnvia = new Account_Usuario();
            Account_Usuario usuarioMail = new Account_Usuario();
            string contents;
            string[] arreg_rut;

            DateTime fechaActual = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second, 0);

            if (usuarioEdit.Accusu_Id > 0)
            {
                arreg_rut = usuarioEdit.Rut_Compuesto.ToString().Replace(".", "").Split('-');
                usuarioEnvia.Accusu_Id = usuarioEdit.Accusu_Id;
                usuarioEnvia.Accusu_Rut = Convert.ToInt32(arreg_rut[0]);
                usuarioEnvia.Accusu_Dv = arreg_rut[1];
                usuarioEnvia.Accusu_Nombre = usuarioEdit.Accusu_Nombre;
                usuarioEnvia.Accusu_Apel_Pater = usuarioEdit.Accusu_Apel_Pater;
                usuarioEnvia.Accusu_Apel_Mater = usuarioEdit.Accusu_Apel_Mater;
                usuarioEnvia.Accusu_Email = usuarioEdit.Accusu_Email;
                usuarioEnvia.Accusu_Fono = usuarioEdit.Accusu_Fono;
                usuarioEnvia.Accusu_Fono_Movil = usuarioEdit.Accusu_Fono_Movil;
                usuarioEnvia.Accusu_Vigencia = usuarioEdit.Accusu_Vigencia;
                usuarioEnvia.Genara_Id = usuarioEdit.Genara_Id;
                response = await client.PostAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Usuario + "/UpdateUsuario", usuarioEnvia);
                contents = await response.Content.ReadAsStringAsync();
                Resultado resultadoExe = JsonConvert.DeserializeObject<Resultado>(contents);
                if (response.StatusCode.ToString().Equals("OK"))
                {
                    TempData["Estado"] = resultadoExe.Estado;
                    TempData["Mensaje"] = resultadoExe.Mensaje;
                }
                else
                {
                    TempData["Estado"] = "ERROR";
                    TempData["Mensaje"] = "Ha ocurrido un error inesperado al actualizar los datos." + response.StatusCode.ToString();
                }
            }
            else
            {
                arreg_rut = usuarioNew.Rut_Compuesto.ToString().Replace(".", "").Split('-');
                usuarioEnvia.Accusu_Id = 0;
                usuarioEnvia.Accusu_Rut = Convert.ToInt32(arreg_rut[0]);
                usuarioEnvia.Accusu_Dv = arreg_rut[1];
                usuarioEnvia.Accusu_Nombre = usuarioNew.Accusu_Nombre;
                usuarioEnvia.Accusu_Apel_Pater = usuarioNew.Accusu_Apel_Pater;
                usuarioEnvia.Accusu_Apel_Mater = usuarioNew.Accusu_Apel_Mater;
                usuarioEnvia.Accusu_Email = usuarioNew.Accusu_Email;
                usuarioEnvia.Accusu_Fono = usuarioNew.Accusu_Fono;
                usuarioEnvia.Accusu_Fono_Movil = usuarioNew.Accusu_Fono_Movil;
                usuarioEnvia.Accestlog_Id = 2;
                usuarioEnvia.Genara_Id = usuarioNew.Genara_Id;
                usuarioEnvia.Password = arreg_rut[0]; // GeneraClaveProvisoria();
                usuarioEnvia.Accusu_Vigencia = "S";
                response = await client.PutAsJsonAsync(ConfigurationManager.AppSettings["ApiAccount"] + Resource.Account_Usuario + "/NewUsuario", usuarioEnvia);
                contents = await response.Content.ReadAsStringAsync();
                Resultado resultadoExe = JsonConvert.DeserializeObject<Resultado>(contents);
                if (response.StatusCode.ToString().Equals("OK"))
                {
                    // Usuario creado exitosamente, ahora generar token seguro para establecer contraseña
                    usuarioMail.Accusu_Nombre = usuarioEnvia.Accusu_Nombre;
                    usuarioMail.Accusu_Apel_Pater = usuarioEnvia.Accusu_Apel_Pater;
                    usuarioMail.Accusu_Apel_Mater = usuarioEnvia.Accusu_Apel_Mater;
                    usuarioMail.Accusu_Email = usuarioEnvia.Accusu_Email;
                    usuarioMail.Accusu_Rut = usuarioEnvia.Accusu_Rut;
                    
                    // Generar token seguro para establecer contraseña inicial
                    await EnviarEnlaceEstablecerContrasena(usuarioMail, "nuevo");
                    
                    TempData["Estado"] = resultadoExe.Estado;
                    TempData["Mensaje"] = resultadoExe.Mensaje + " Se ha enviado un correo con instrucciones para establecer la contraseña.";
                }
                else
                {
                    TempData["Estado"] = "ERROR";
                    TempData["Mensaje"] = "Ha ocurrido un error inesperado al crear usuario." + response.StatusCode.ToString();
                }

            }

            ViewBag.Message = "Mantenedores";
            ViewBag.Message2 = "Usuarios";
            return RedirectToAction("Index", "Usuario");

        }

        private string GeneraClaveProvisoria()
        {

            var characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var Charsarr = new char[8];
            var random = new Random();

            for (int i = 0; i < Charsarr.Length; i++)
            {
                Charsarr[i] = characters[random.Next(characters.Length)];
            }
            string resultString = new String(Charsarr);
            return resultString;
        }

        private async Task<bool> EnviarCorreoResetClave(Account_Usuario usuario)
        {
            try
            {
                // Leer configuración desde Web.config
                string smtpHost = ConfigurationManager.AppSettings["SmtpHost"];
                string smtpPortStr = ConfigurationManager.AppSettings["SmtpPort"];
                string smtpEnableSSLStr = ConfigurationManager.AppSettings["SmtpEnableSSL"];
                string smtpUser = ConfigurationManager.AppSettings["SmtpUser"];
                string smtpPassword = ConfigurationManager.AppSettings["SmtpPassword"];
                string smtpFromEmail = ConfigurationManager.AppSettings["SmtpFromEmail"];
                string smtpFromName = ConfigurationManager.AppSettings["SmtpFromName"];
                string smtpTimeoutStr = ConfigurationManager.AppSettings["SmtpTimeout"];

                // Validar configuración requerida
                if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpUser) || 
                    string.IsNullOrEmpty(smtpPassword) || string.IsNullOrEmpty(smtpFromEmail))
                {
                    System.Diagnostics.Debug.WriteLine("Error: Configuración de correo incompleta en Web.config");
                    return false;
                }

                // Parsear valores
                int smtpPort = int.TryParse(smtpPortStr, out smtpPort) ? smtpPort : 587;
                bool smtpEnableSSL = bool.TryParse(smtpEnableSSLStr, out smtpEnableSSL) ? smtpEnableSSL : true;
                int smtpTimeout = int.TryParse(smtpTimeoutStr, out smtpTimeout) ? smtpTimeout : 30000;

                // Importar namespaces necesarios
                using (var smtpClient = new System.Net.Mail.SmtpClient(smtpHost, smtpPort))
                {
                    smtpClient.Credentials = new System.Net.NetworkCredential(smtpUser, smtpPassword);
                    smtpClient.EnableSsl = smtpEnableSSL;
                    smtpClient.Timeout = smtpTimeout;

                    // Crear mensaje
                    using (var message = new System.Net.Mail.MailMessage())
                    {
                        // Configurar remitente
                        message.From = new System.Net.Mail.MailAddress(smtpFromEmail, smtpFromName ?? "Sistema de Gestión");
                        
                        // Configurar destinatario
                        message.To.Add(new System.Net.Mail.MailAddress(usuario.Accusu_Email));
                        
                        // Configurar asunto y contenido
                        message.Subject = "Reset de Clave de Acceso - Sistema de Gestión";
                        message.IsBodyHtml = true;
                        message.Body = GenerarCuerpoCorreoReset(usuario);

                        // Configurar prioridad
                        message.Priority = System.Net.Mail.MailPriority.Normal;

                        // Enviar correo
                        await smtpClient.SendMailAsync(message);
                        
                        System.Diagnostics.Debug.WriteLine($"Correo enviado exitosamente a: {usuario.Accusu_Email}");
                        return true;
                    }
                }
            }
            catch (System.Net.Mail.SmtpException smtpEx)
            {
                System.Diagnostics.Debug.WriteLine($"Error SMTP al enviar correo: {smtpEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error general al enviar correo: {ex.Message}");
                return false;
            }
        }

        private string GenerarCuerpoCorreoReset(Account_Usuario usuario)
        {
            string nombreCompleto = $"{usuario.Accusu_Nombre} {usuario.Accusu_Apel_Pater} {usuario.Accusu_Apel_Mater}".Trim();
            
            return $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='UTF-8'>
                    <style>
                        body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
                        .container {{ max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
                        .header {{ background-color: #ffc107; color: #212529; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; margin: -20px -20px 20px -20px; }}
                        .password-box {{ background-color: #fff3cd; border: 2px solid #ffc107; padding: 15px; border-radius: 5px; text-align: center; margin: 20px 0; }}
                        .password {{ font-size: 18px; font-weight: bold; color: #856404; letter-spacing: 2px; }}
                        .warning {{ background-color: #f8d7da; border-left: 4px solid #dc3545; padding: 10px; margin: 20px 0; color: #721c24; }}
                        .footer {{ margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6; text-align: center; color: #6c757d; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>🔑 Reset de Clave</h1>
                        </div>
                        <h2>Hola {nombreCompleto},</h2>
                        <p>Su clave de acceso al <strong>Sistema de Gestión Administrativa</strong> ha sido reseteada según su solicitud.</p>
                        <p><strong>Usuario:</strong> {usuario.Accusu_Email}</p>
                        <div class='password-box'>
                            <p><strong>Nueva Clave Temporal:</strong></p>
                            <div class='password'>{usuario.Password}</div>
                        </div>
                        <div class='warning'>
                            <strong>⚠️ Importante:</strong> Por seguridad, debe cambiar esta clave temporal al ingresar al sistema.
                        </div>
                        <div class='warning'>
                            <strong>🔒 Seguridad:</strong> Si usted NO solicitó este cambio, contacte inmediatamente al administrador del sistema.
                        </div>
                        <p>Fecha y hora del reset: <strong>{DateTime.Now:dd/MM/yyyy HH:mm:ss}</strong></p>
                        <br>
                        <p>Saludos cordiales,<br><strong>Equipo de Administración</strong></p>
                        <div class='footer'>
                            <p>Este es un correo automático, por favor no responda a este mensaje.</p>
                            <p>© {DateTime.Now.Year} Sistema de Gestión Administrativa. Todos los derechos reservados.</p>
                        </div>
                    </div>
                </body>
                </html>";
        }

        [HttpPost]
        public async Task<JsonResult> CambioClave(int usuarioId, int rut, string dv, string email, string nombreCompleto = "")
        {
            try
            {
                // Debug: Verificar que se están recibiendo los parámetros
                System.Diagnostics.Debug.WriteLine($"=== INICIO CambioClave ===");
                System.Diagnostics.Debug.WriteLine($"CambioClave - usuarioId: {usuarioId}, rut: {rut}, dv: {dv}, email: {email}, nombre: {nombreCompleto}");
                
                // Verificar que tenemos los datos básicos
                if (usuarioId <= 0 || rut <= 0 || string.IsNullOrEmpty(email))
                {
                    var validationError = new { 
                        success = false, 
                        message = "Faltan datos requeridos para el reset de clave." 
                    };
                    System.Diagnostics.Debug.WriteLine($"VALIDATION ERROR: {JsonConvert.SerializeObject(validationError)}");
                    return Json(validationError, JsonRequestBehavior.AllowGet);
                }

                HttpClient client = new HttpClient();
                HttpResponseMessage response;
                Account_Usuario usuarioDto = new Account_Usuario();
                Account_Usuario usuarioMail = new Account_Usuario();
                string contents;

                // Preparar datos del usuario para el reset de clave usando Account_Usuario
                usuarioDto.Accusu_Id = usuarioId;
                usuarioDto.Accusu_Rut = rut;
                usuarioDto.Accusu_Dv = dv ?? "";
                usuarioDto.Accusu_Email = email;
                usuarioDto.Accusu_Vigencia = "S";
                usuarioDto.Accestlog_Id = 2; // Setea en valor 2 para pedir el cambio de clave al conectarse, ya que se esta inicializando la clave 
                usuarioDto.Password = rut.ToString(); // Generar nueva clave temporal

                // Debug: Verificar URL de la API
                string baseUrl = ConfigurationManager.AppSettings["ApiAccount"];
                string endpoint = Resource.Account_Usuario;
                string apiUrl = $"{baseUrl}{endpoint}/UpdateUsuarioSetPass";
                System.Diagnostics.Debug.WriteLine($"API URL: {apiUrl}");
                System.Diagnostics.Debug.WriteLine($"Datos enviados: Id={usuarioDto.Accusu_Id}, Rut={usuarioDto.Accusu_Rut}, Email={usuarioDto.Accusu_Email}");

                // Verificar configuración de API
                if (string.IsNullOrEmpty(baseUrl))
                {
                    var configError = new { 
                        success = false, 
                        message = "No se ha configurado la URL de la API Account en Web.config" 
                    };
                    System.Diagnostics.Debug.WriteLine($"CONFIG ERROR: {JsonConvert.SerializeObject(configError)}");
                    return Json(configError, JsonRequestBehavior.AllowGet);
                }

                // Llamar a la API UpdateUsuarioSetPass con Account_Usuario
                response = await client.PostAsJsonAsync(apiUrl, usuarioDto);
                contents = await response.Content.ReadAsStringAsync();
                
                // Debug: Verificar respuesta de la API
                System.Diagnostics.Debug.WriteLine($"API Response Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"API Response Content: {contents}");
                
                if (response.IsSuccessStatusCode)
                {
                    Resultado resultadoExe = null;
                    try 
                    {
                        resultadoExe = JsonConvert.DeserializeObject<Resultado>(contents);
                    }
                    catch (Exception jsonEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error deserializando JSON: {jsonEx.Message}");
                        var parseError = new { 
                            success = false, 
                            message = "Error procesando respuesta de la API: " + jsonEx.Message 
                        };
                        System.Diagnostics.Debug.WriteLine($"JSON PARSE ERROR: {JsonConvert.SerializeObject(parseError)}");
                        return Json(parseError, JsonRequestBehavior.AllowGet);
                    }
                    
                    if (resultadoExe != null && resultadoExe.Estado == "OK")
                    {
                        // Preparar datos para enviar enlace seguro
                        usuarioMail.Accusu_Id = usuarioId;
                        usuarioMail.Accusu_Rut = rut;
                        usuarioMail.Accusu_Email = email;
                        
                        // Si tenemos el nombre completo desde el parámetro, usarlo directamente
                        if (!string.IsNullOrEmpty(nombreCompleto))
                        {
                            var partesNombre = nombreCompleto.Trim().Split(' ');
                            usuarioMail.Accusu_Nombre = partesNombre.Length > 0 ? partesNombre[0] : "Usuario";
                            usuarioMail.Accusu_Apel_Pater = partesNombre.Length > 1 ? partesNombre[1] : "";
                            usuarioMail.Accusu_Apel_Mater = partesNombre.Length > 2 ? string.Join(" ", partesNombre.Skip(2)) : "";
                        }
                        else
                        {
                            // Fallback: obtener datos completos del usuario desde la API
                            try
                            {
                                var jsonUsuario = await client.GetStringAsync($"{baseUrl}{endpoint}/{usuarioId}");
                                Account_Usuario usuarioCompleto = JsonConvert.DeserializeObject<Account_Usuario>(jsonUsuario);

                                usuarioMail.Accusu_Nombre = usuarioCompleto?.Accusu_Nombre ?? "Usuario";
                                usuarioMail.Accusu_Apel_Pater = usuarioCompleto?.Accusu_Apel_Pater ?? "";
                                usuarioMail.Accusu_Apel_Mater = usuarioCompleto?.Accusu_Apel_Mater ?? "";
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"Error obteniendo datos del usuario: {ex.Message}");
                                // Usar datos básicos por defecto
                                usuarioMail.Accusu_Nombre = "Usuario";
                                usuarioMail.Accusu_Apel_Pater = "";
                                usuarioMail.Accusu_Apel_Mater = "";
                            }
                        }
                        
                        // Enviar enlace seguro para establecer nueva contraseña
                        bool enlaceEnviado = await EnviarEnlaceEstablecerContrasena(usuarioMail, "reset");
                        
                        var jsonResult = new JsonResult();
                        
                        if (enlaceEnviado)
                        {
                            var successResult = new { 
                                success = true, 
                                message = $"Se ha enviado un enlace seguro para restablecer la contraseña de {usuarioMail.Accusu_Nombre} {usuarioMail.Accusu_Apel_Pater} al correo {email}. El enlace es válido por 24 horas." 
                            };
                            System.Diagnostics.Debug.WriteLine($"SUCCESS RESULT: {JsonConvert.SerializeObject(successResult)}");
                            jsonResult.Data = successResult;
                        }
                        else
                        {
                            var fallbackResult = new { 
                                success = true, 
                                message = $"La clave ha sido reseteada exitosamente para {usuarioMail.Accusu_Nombre} {usuarioMail.Accusu_Apel_Pater}. Nueva clave temporal: {usuarioDto.Password}. Sin embargo, no se pudo enviar el correo de notificación. Por favor, verifique la configuración SMTP." 
                            };
                            System.Diagnostics.Debug.WriteLine($"FALLBACK RESULT: {JsonConvert.SerializeObject(fallbackResult)}");
                            jsonResult.Data = fallbackResult;
                        }
                        
                        jsonResult.JsonRequestBehavior = JsonRequestBehavior.AllowGet;
                        return jsonResult;
                    }
                    else
                    {
                        string mensaje = resultadoExe?.Mensaje ?? "Error desconocido en la respuesta de la API";
                        var errorResult = new { 
                            success = false, 
                            message = mensaje 
                        };
                        System.Diagnostics.Debug.WriteLine($"ERROR RESULT: {JsonConvert.SerializeObject(errorResult)}");
                        return Json(errorResult, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    var errorResult = new { 
                        success = false, 
                        message = $"Error al comunicarse con la API: {response.StatusCode} - {contents}" 
                    };
                    System.Diagnostics.Debug.WriteLine($"API ERROR RESULT: {JsonConvert.SerializeObject(errorResult)}");
                    return Json(errorResult, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en CambioClave: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                var errorResult = new { 
                    success = false, 
                    message = "Ha ocurrido un error inesperado: " + ex.Message 
                };
                System.Diagnostics.Debug.WriteLine($"EXCEPTION RESULT: {JsonConvert.SerializeObject(errorResult)}");
                return Json(errorResult, JsonRequestBehavior.AllowGet);
            }
        }

        private async Task<bool> EnviarEnlaceEstablecerContrasena(Account_Usuario usuario, string tipoOperacion)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== INICIO EnviarEnlaceEstablecerContrasena ===");
                System.Diagnostics.Debug.WriteLine($"Usuario: {usuario.Accusu_Email}, Tipo: {tipoOperacion}");
                System.Diagnostics.Debug.WriteLine($"UserId: {usuario.Accusu_Id}, UserRut: {usuario.Accusu_Rut}");

                // Usar el servicio directamente en lugar de la API
                var passwordService = new GestionAdministracionWeb.Utility.ExternalPasswordChangeService();

                // Crear request para generar token
                var tokenRequest = new GestionAdministracionWeb.Models.ExternalPasswordChangeRequest
                {
                    ApiKey = ConfigurationManager.AppSettings["ExternalApiKey"] ?? "SV2025-API-KEY-CHANGE-PASSWORD",
                    UserId = (int?)usuario.Accusu_Id,
                    UserRut = (int?)usuario.Accusu_Rut,
                    UserEmail = usuario.Accusu_Email,
                    OriginSystem = "SistemaAdministracion",
                    RedirectUrl = Request.Url.Scheme + "://" + Request.Url.Authority
                };

                System.Diagnostics.Debug.WriteLine($"Request creado - ApiKey: {tokenRequest.ApiKey}");
                System.Diagnostics.Debug.WriteLine($"Request creado - UserId: {tokenRequest.UserId}, UserRut: {tokenRequest.UserRut}");
                System.Diagnostics.Debug.WriteLine($"Request creado - Email: {tokenRequest.UserEmail}, Origin: {tokenRequest.OriginSystem}");

                // Generar token usando el servicio directamente
                var token = passwordService.GenerateSecureToken(tokenRequest);

                if (string.IsNullOrEmpty(token))
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: No se pudo generar el token");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"Token generado exitosamente: {token}");

                // Generar URL del enlace
                var baseUrl = Request.Url.Scheme + "://" + Request.Url.Authority;
                var changePasswordUrl = $"{baseUrl}/ExternalPasswordChange/ChangePassword?token={token}";
                
                System.Diagnostics.Debug.WriteLine($"URL generada: {changePasswordUrl}");

                // Enviar correo con enlace
                bool correoEnviado = await EnviarCorreoConEnlace(usuario, changePasswordUrl, tipoOperacion);

                if (correoEnviado)
                {
                    System.Diagnostics.Debug.WriteLine($"=== FIN EnviarEnlaceEstablecerContrasena EXITOSO ===");
                    return true;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR: No se pudo enviar el correo electrónico");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en EnviarEnlaceEstablecerContrasena: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        private async Task<bool> EnviarCorreoConEnlace(Account_Usuario usuario, string enlace, string tipoOperacion)
        {
            try
            {
                var nombreCompleto = $"{usuario.Accusu_Nombre} {usuario.Accusu_Apel_Pater} {usuario.Accusu_Apel_Mater}".Trim();
                
                string asunto = "";
                int tipoCorreo = 0;
                
                switch (tipoOperacion.ToLower())
                {
                    case "nuevo":
                        asunto = "Bienvenido al Ecosistema SOLOVERDE - Establezca su Contraseña";
                        tipoCorreo = 5; // Nuevo tipo para establecer contraseña inicial
                        break;
                    case "reset":
                        asunto = "Restablecimiento de Contraseña - Ecosistema SOLOVERDE";
                        tipoCorreo = 6; // Nuevo tipo para restablecer contraseña
                        break;
                    default:
                        asunto = "Establecer Contraseña - Ecosistema SOLOVERDE";
                        tipoCorreo = 5;
                        break;
                }

                // Crear usuario temporal para el correo (sin incluir el enlace en Password)
                var usuarioCorreo = new Account_Usuario
                {
                    Accusu_Nombre = usuario.Accusu_Nombre,
                    Accusu_Apel_Pater = usuario.Accusu_Apel_Pater,
                    Accusu_Apel_Mater = usuario.Accusu_Apel_Mater,
                    Accusu_Email = usuario.Accusu_Email
                };

                var mailService = new MailService();
                bool resultado = await mailService.SendEmailAsync(asunto, tipoCorreo, usuarioCorreo, enlace);

                if (resultado)
                {
                    System.Diagnostics.Debug.WriteLine($"Correo '{asunto}' enviado exitosamente a: {usuario.Accusu_Email}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"No se pudo enviar el correo '{asunto}' a: {usuario.Accusu_Email}");
                }

                return resultado;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error enviando correo con enlace: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                return false; // Devolver false en lugar de lanzar excepción
            }
        }

    }
}