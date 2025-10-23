using System;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using GestionAdministracionWeb.Models;
using GestionAdministracionWeb.Utility;
using Newtonsoft.Json;

namespace GestionAdministracionWeb.Controllers
{
    [AllowAnonymous]
    public class ExternalPasswordChangeController : Controller
    {
        private readonly ExternalPasswordChangeService _passwordService;

        public ExternalPasswordChangeController()
        {
            _passwordService = new ExternalPasswordChangeService();
        }

        [HttpGet]
        public ActionResult ChangePassword(string token)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== ChangePassword GET iniciado ===");
                System.Diagnostics.Debug.WriteLine($"Token recibido: {token}");
                System.Diagnostics.Debug.WriteLine($"Request.Url: {Request.Url}");
                System.Diagnostics.Debug.WriteLine($"HttpContext válido: {HttpContext != null}");

                if (string.IsNullOrEmpty(token))
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: Token vacío");
                    ViewBag.Error = "Token de seguridad requerido";
                    return View("Error");
                }

                System.Diagnostics.Debug.WriteLine("Validando token...");
                var tokenData = _passwordService.ValidateToken(token);
                
                if (tokenData == null)
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: Token inválido o no encontrado");
                    ViewBag.Error = "El enlace ha expirado o es inválido. Solicite un nuevo enlace desde la aplicación de origen.";
                    return View("Error");
                }

                System.Diagnostics.Debug.WriteLine($"Token válido - Usuario: {tokenData.UserEmail}, Sistema: {tokenData.OriginSystem}");

                var model = new PasswordChangeForm
                {
                    Token = token,
                    UserEmail = tokenData.UserEmail,
                    OriginSystem = tokenData.OriginSystem,
                    RedirectUrl = tokenData.RedirectUrl
                };

                ViewBag.ExpiresAt = tokenData.ExpiresAt;
                ViewBag.OriginSystem = tokenData.OriginSystem;

                System.Diagnostics.Debug.WriteLine("Modelo creado exitosamente, retornando vista ChangePassword");
                System.Diagnostics.Debug.WriteLine($"Model.UserEmail: {model.UserEmail}");
                System.Diagnostics.Debug.WriteLine($"Model.Token: {model.Token}");

                return View(model);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EXCEPCION en ChangePassword GET: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                ViewBag.Error = "Error cargando la página de cambio de clave: " + ex.Message;
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangePassword(PasswordChangeForm model)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== ChangePassword POST iniciado ===");
                System.Diagnostics.Debug.WriteLine($"Token recibido: {model.Token}");
                System.Diagnostics.Debug.WriteLine($"Email: {model.UserEmail}");
                System.Diagnostics.Debug.WriteLine($"ModelState válido: {ModelState.IsValid}");

                if (!ModelState.IsValid)
                {
                    System.Diagnostics.Debug.WriteLine("ModelState inválido:");
                    foreach (var error in ModelState)
                    {
                        System.Diagnostics.Debug.WriteLine($"  {error.Key}: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                    }

                    var tokenData = _passwordService.ValidateToken(model.Token);
                    if (tokenData != null)
                    {
                        ViewBag.ExpiresAt = tokenData.ExpiresAt;
                        ViewBag.OriginSystem = tokenData.OriginSystem;
                    }
                    return View(model);
                }

                System.Diagnostics.Debug.WriteLine("Validando token...");
                
                // Validar token nuevamente
                var tokenInfo = _passwordService.ValidateToken(model.Token);
                if (tokenInfo == null)
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: Token inválido o expirado");
                    ViewBag.Error = "El enlace ha expirado o es inválido";
                    return View("Error");
                }

                System.Diagnostics.Debug.WriteLine($"Token válido - Usuario: {tokenInfo.UserEmail}");

                // Llamar a la API para cambiar la contraseña
                System.Diagnostics.Debug.WriteLine("Llamando a UpdatePasswordInApi...");
                var success = await UpdatePasswordInApi(tokenInfo, model.NewPassword);
                
                System.Diagnostics.Debug.WriteLine($"UpdatePasswordInApi resultado: {success}");
                
                if (success)
                {
                    System.Diagnostics.Debug.WriteLine("Marcando token como usado...");
                    _passwordService.MarkTokenAsUsed(model.Token);

                    System.Diagnostics.Debug.WriteLine("Enviando correo de confirmación...");
                    await SendPasswordChangeConfirmationEmail(tokenInfo, model.NewPassword);

                    System.Diagnostics.Debug.WriteLine("Proceso completado exitosamente");
                    ViewBag.Success = true;
                    ViewBag.OriginSystem = tokenInfo.OriginSystem;
                    ViewBag.RedirectUrl = tokenInfo.RedirectUrl;
                    ViewBag.UserEmail = tokenInfo.UserEmail;

                    return View("Success");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: UpdatePasswordInApi falló");
                    ModelState.AddModelError("", "Error actualizando la contraseña. Intente nuevamente.");
                    ViewBag.ExpiresAt = tokenInfo.ExpiresAt;
                    ViewBag.OriginSystem = tokenInfo.OriginSystem;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EXCEPCION en ChangePassword POST: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                ViewBag.Error = "Ha ocurrido un error al procesar su solicitud de cambio de contraseña.";
                return View("Error");
            }
        }

        private async Task<bool> UpdatePasswordInApi(PasswordChangeToken tokenInfo, string newPassword)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    // Crear objeto usuario para actualizar contraseña
                    var usuarioUpdate = new Account_Usuario
                    {
                        Accusu_Id = tokenInfo.UserId ?? 0,
                        Accusu_Rut = tokenInfo.UserRut ?? 0,
                        Accusu_Email = tokenInfo.UserEmail,
                        Password = newPassword,
                        Accestlog_Id = 3, // Estado 3 = Usuario habilitado para acceder a cualquier sistema
                        Accusu_Vigencia = "S" // Asegurar que esté vigente
                    };

                    // Si no tenemos ID, buscar por email y completar datos
                    if (usuarioUpdate.Accusu_Id == 0)
                    {
                        var getUserUrl = $"{ConfigurationManager.AppSettings["ApiAccount"]}{Resource.Account_UsuarioMail}?email={tokenInfo.UserEmail}";
                        var getUserResponse = await client.GetStringAsync(getUserUrl);
                        var userData = JsonConvert.DeserializeObject<Account_Usuario>(getUserResponse);
                        
                        if (userData != null)
                        {
                            usuarioUpdate.Accusu_Id = userData.Accusu_Id;
                            usuarioUpdate.Accusu_Rut = userData.Accusu_Rut;
                            usuarioUpdate.Accusu_Dv = userData.Accusu_Dv;
                        }
                    }
                    else if (string.IsNullOrEmpty(usuarioUpdate.Accusu_Dv))
                    {
                        // Si tenemos ID pero no DV, obtener los datos completos
                        var getUserUrl = $"{ConfigurationManager.AppSettings["ApiAccount"]}{Resource.Account_Usuario}/{tokenInfo.UserId}";
                        try
                        {
                            var getUserResponse = await client.GetStringAsync(getUserUrl);
                            var userData = JsonConvert.DeserializeObject<Account_Usuario>(getUserResponse);
                            
                            if (userData != null)
                            {
                                usuarioUpdate.Accusu_Dv = userData.Accusu_Dv;
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Error obteniendo DV del usuario: {ex.Message}");
                        }
                    }

                    // Log de depuración
                    System.Diagnostics.Debug.WriteLine($"=== UpdatePasswordInApi ===");
                    System.Diagnostics.Debug.WriteLine($"Usuario ID: {usuarioUpdate.Accusu_Id}");
                    System.Diagnostics.Debug.WriteLine($"Usuario RUT: {usuarioUpdate.Accusu_Rut}-{usuarioUpdate.Accusu_Dv}");
                    System.Diagnostics.Debug.WriteLine($"Usuario Email: {usuarioUpdate.Accusu_Email}");
                    System.Diagnostics.Debug.WriteLine($"Accestlog_Id: {usuarioUpdate.Accestlog_Id}");
                    System.Diagnostics.Debug.WriteLine($"Vigencia: {usuarioUpdate.Accusu_Vigencia}");

                    // Llamar a la API para actualizar contraseña
                    var apiUrl = $"{ConfigurationManager.AppSettings["ApiAccount"]}{Resource.Account_Usuario}/UpdateUsuarioSetPass";
                    System.Diagnostics.Debug.WriteLine($"Llamando API: {apiUrl}");
                    
                    var response = await client.PostAsJsonAsync(apiUrl, usuarioUpdate);
                    var content = await response.Content.ReadAsStringAsync();

                    System.Diagnostics.Debug.WriteLine($"Respuesta API - Status: {response.StatusCode}");
                    System.Diagnostics.Debug.WriteLine($"Respuesta API - Content: {content}");

                    if (response.IsSuccessStatusCode)
                    {
                        try
                        {
                            var resultado = JsonConvert.DeserializeObject<Resultado>(content);
                            System.Diagnostics.Debug.WriteLine($"Deserialización exitosa - Estado: {resultado?.Estado}, Mensaje: {resultado?.Mensaje}");
                            
                            var esExitoso = resultado?.Estado == "OK";
                            System.Diagnostics.Debug.WriteLine($"Resultado procesado - Estado: {resultado?.Estado}, Éxito: {esExitoso}");
                            
                            if (!esExitoso)
                            {
                                System.Diagnostics.Debug.WriteLine($"ATENCION: API devolvió éxito HTTP pero Estado != OK. Estado real: {resultado?.Estado}");
                            }
                            
                            return esExitoso;
                        }
                        catch (JsonException jsonEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"Error deserializando JSON: {jsonEx.Message}");
                            System.Diagnostics.Debug.WriteLine($"JSON recibido: {content}");
                            return false;
                        }
                    }

                    System.Diagnostics.Debug.WriteLine($"Error API: {response.StatusCode} - {content}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error actualizando contraseña en API: {ex.Message}");
                return false;
            }
        }

        private async Task SendPasswordChangeConfirmationEmail(PasswordChangeToken tokenInfo, string newPassword)
        {
            try
            {
                Account_Usuario usuarioCompleto = null;
                
                // Obtener datos completos del usuario desde la API
                using (var client = new HttpClient())
                {
                    try
                    {
                        var baseUrl = ConfigurationManager.AppSettings["ApiAccount"];
                        
                        // Intentar primero por ID si está disponible
                        if (tokenInfo.UserId.HasValue && tokenInfo.UserId > 0)
                        {
                            var apiUrlById = $"{baseUrl}{Resource.Account_Usuario}/{tokenInfo.UserId}";
                            System.Diagnostics.Debug.WriteLine($"Intentando obtener usuario por ID: {apiUrlById}");
                            
                            var responseById = await client.GetAsync(apiUrlById);
                            if (responseById.IsSuccessStatusCode)
                            {
                                var contentById = await responseById.Content.ReadAsStringAsync();
                                usuarioCompleto = JsonConvert.DeserializeObject<Account_Usuario>(contentById);
                                System.Diagnostics.Debug.WriteLine($"Usuario obtenido por ID exitosamente: {usuarioCompleto?.Accusu_Nombre}");
                            }
                        }
                        
                        // Si no funcionó por ID, intentar por email
                        if (usuarioCompleto == null)
                        {
                            var apiUrlByEmail = $"{baseUrl}{Resource.Account_UsuarioMail}?email={tokenInfo.UserEmail}";
                            System.Diagnostics.Debug.WriteLine($"Intentando obtener usuario por email: {apiUrlByEmail}");
                            
                            var responseByEmail = await client.GetAsync(apiUrlByEmail);
                            if (responseByEmail.IsSuccessStatusCode)
                            {
                                var contentByEmail = await responseByEmail.Content.ReadAsStringAsync();
                                usuarioCompleto = JsonConvert.DeserializeObject<Account_Usuario>(contentByEmail);
                                System.Diagnostics.Debug.WriteLine($"Usuario obtenido por email exitosamente: {usuarioCompleto?.Accusu_Nombre}");
                            }
                        }
                    }
                    catch (Exception apiEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error obteniendo datos del usuario desde API: {apiEx.Message}");
                    }
                }

                // Si obtuvimos los datos del usuario, usar esos
                if (usuarioCompleto != null)
                {
                    usuarioCompleto.Password = "****"; // No enviar la contraseña real por correo
                    
                    var mailService = new MailService();
                    await mailService.SendEmailAsync(
                        "Confirmación de Cambio de Contraseña - Sistema de Gestión", 
                        4, // Tipo para confirmación de cambio
                        usuarioCompleto
                    );

                    System.Diagnostics.Debug.WriteLine($"Correo de confirmación enviado a: {tokenInfo.UserEmail} para {usuarioCompleto.Accusu_Nombre}");
                    return;
                }

                // Fallback: usar datos básicos disponibles solo si no se pudo obtener de la API
                System.Diagnostics.Debug.WriteLine("ADVERTENCIA: No se pudieron obtener datos del usuario, usando fallback básico");
                var usuario = new Account_Usuario
                {
                    Accusu_Email = tokenInfo.UserEmail,
                    Password = "****", // No enviar la contraseña real por correo
                    Accusu_Nombre = "Usuario", // Fallback
                    Accusu_Apel_Pater = "",
                    Accusu_Apel_Mater = ""
                };

                var mailServiceFallback = new MailService();
                await mailServiceFallback.SendEmailAsync(
                    "Confirmación de Cambio de Contraseña - Sistema de Gestión", 
                    4, // Tipo para confirmación de cambio
                    usuario
                );

                System.Diagnostics.Debug.WriteLine($"Correo de confirmación enviado a: {tokenInfo.UserEmail} (usando datos básicos)");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error enviando correo de confirmación: {ex.Message}");
                // No fallar el proceso si no se puede enviar el correo
            }
        }

        public ActionResult Error()
        {
            return View();
        }

        public ActionResult Success()
        {
            return View();
        }

        // Método de depuración temporal
        public ActionResult DebugToken(string token)
        {
            try
            {
                ViewBag.TokenReceived = token;
                ViewBag.TokenInfo = "Token no encontrado";
                ViewBag.ActiveTokensCount = 0;
                
                if (!string.IsNullOrEmpty(token))
                {
                    var tokenData = _passwordService.ValidateToken(token);
                    if (tokenData != null)
                    {
                        ViewBag.TokenInfo = $"Token válido - Usuario: {tokenData.UserEmail}, Expira: {tokenData.ExpiresAt}";
                    }
                    else
                    {
                        ViewBag.TokenInfo = "Token inválido o expirado";
                    }
                }
                
                return View("Debug");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Debug");
            }
        }

        // Endpoint temporal para generar token de prueba
        public ActionResult GenerateTestToken(string email = "test@example.com")
        {
            try
            {
                var request = new ExternalPasswordChangeRequest
                {
                    UserEmail = email,
                    UserId = 999,
                    UserRut = 12345678,
                    OriginSystem = "TEST_SYSTEM",
                    RedirectUrl = "https://localhost:44331/Usuario",
                    RequestId = Guid.NewGuid().ToString()
                };

                var token = _passwordService.GenerateSecureToken(request);
                
                ViewBag.GeneratedToken = token;
                ViewBag.TestUrl = $"https://localhost:44331/ExternalPasswordChange/ChangePassword?token={token}";
                ViewBag.Email = email;
                
                return View("TestToken");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Debug");
            }
        }

        // Endpoint para probar cualquier token paso a paso
        public ActionResult TestToken(string token)
        {
            try
            {
                ViewBag.TokenReceived = token;
                ViewBag.Step1 = "❌";
                ViewBag.Step2 = "❌";
                ViewBag.Step3 = "❌";
                ViewBag.Step4 = "❌";
                
                // Paso 1: Verificar que el token no esté vacío
                if (!string.IsNullOrEmpty(token))
                {
                    ViewBag.Step1 = "✅ Token recibido correctamente";
                    
                    // Paso 2: Intentar validar el token
                    try
                    {
                        var tokenData = _passwordService.ValidateToken(token);
                        
                        if (tokenData != null)
                        {
                            ViewBag.Step2 = "✅ Token validado exitosamente";
                            ViewBag.TokenData = $"Usuario: {tokenData.UserEmail}, Expira: {tokenData.ExpiresAt}, Usado: {tokenData.IsUsed}";
                            
                            // Paso 3: Crear modelo
                            try
                            {
                                var model = new PasswordChangeForm
                                {
                                    Token = token,
                                    UserEmail = tokenData.UserEmail,
                                    OriginSystem = tokenData.OriginSystem,
                                    RedirectUrl = tokenData.RedirectUrl
                                };
                                ViewBag.Step3 = "✅ Modelo creado exitosamente";
                                ViewBag.ModelInfo = $"Email: {model.UserEmail}, Sistema: {model.OriginSystem}";
                                
                                // Paso 4: Simular retorno de vista
                                ViewBag.Step4 = "✅ Todo listo para mostrar vista ChangePassword";
                                ViewBag.RedirectUrl = $"/ExternalPasswordChange/ChangePassword?token={token}";
                            }
                            catch (Exception modelEx)
                            {
                                ViewBag.Step3 = $"❌ Error creando modelo: {modelEx.Message}";
                            }
                        }
                        else
                        {
                            ViewBag.Step2 = "❌ Token inválido o expirado";
                        }
                    }
                    catch (Exception validationEx)
                    {
                        ViewBag.Step2 = $"❌ Error validando token: {validationEx.Message}";
                    }
                }
                else
                {
                    ViewBag.Step1 = "❌ Token vacío o nulo";
                }
                
                return View("TokenTest");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Debug");
            }
        }
    }
}