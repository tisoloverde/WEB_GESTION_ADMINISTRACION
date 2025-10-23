using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using GestionAdministracionWeb.Models;

namespace GestionAdministracionWeb.Utility
{
    public class MailService
    {
        public async Task<bool> SendEmailAsync(string subject, int tipoCorreo, Account_Usuario usuario)
        {
            return await SendEmailAsync(subject, tipoCorreo, usuario, "");
        }

        public async Task<bool> SendEmailAsync(string subject, int tipoCorreo, Account_Usuario usuario, string enlaceSeguro)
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

                // Configurar cliente SMTP
                using (var smtpClient = new SmtpClient(smtpHost, smtpPort))
                {
                    smtpClient.Credentials = new NetworkCredential(smtpUser, smtpPassword);
                    smtpClient.EnableSsl = smtpEnableSSL;
                    smtpClient.Timeout = smtpTimeout;

                    // Crear mensaje
                    using (var message = new MailMessage())
                    {
                        // Configurar remitente
                        message.From = new MailAddress(smtpFromEmail, smtpFromName ?? "Sistema de Administración Soloverde");
                        
                        // Configurar destinatario
                        message.To.Add(new MailAddress(usuario.Accusu_Email));
                        
                        // Configurar asunto y contenido
                        message.Subject = subject;
                        message.IsBodyHtml = true;
                        message.Body = GenerarCuerpoCorreo(tipoCorreo, usuario, enlaceSeguro);
                        
                        // Asegurar codificación UTF-8
                        message.BodyEncoding = System.Text.Encoding.UTF8;
                        message.SubjectEncoding = System.Text.Encoding.UTF8;

                        // Configurar prioridad
                        message.Priority = MailPriority.Normal;

                        // Enviar correo
                        await smtpClient.SendMailAsync(message);
                        
                        System.Diagnostics.Debug.WriteLine($"Correo enviado exitosamente a: {usuario.Accusu_Email}");
                        return true;
                    }
                }
            }
            catch (SmtpException smtpEx)
            {
                System.Diagnostics.Debug.WriteLine($"Error SMTP al enviar correo: {smtpEx.Message}");
                System.Diagnostics.Debug.WriteLine($"StatusCode: {smtpEx.StatusCode}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error general al enviar correo: {ex.Message}");
                return false;
            }
        }

        private string GetBaseUrl()
        {
            try
            {
                // Intentar obtener URL del contexto HTTP actual
                if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Request != null)
                {
                    var request = System.Web.HttpContext.Current.Request;
                    return $"{request.Url.Scheme}://{request.Url.Authority}";
                }
                
                // Fallback a configuración
                string baseUrl = ConfigurationManager.AppSettings["BaseUrl"];
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    return baseUrl;
                }
                
                // Fallback por defecto
                return "https://localhost:44331";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo URL base: {ex.Message}");
                return "https://localhost:44331"; // URL por defecto
            }
        }

        private string GetLogoBase64()
        {
            try
            {
                // Intentar cargar la imagen desde el sistema de archivos
                string logoPath = System.Web.HttpContext.Current?.Server?.MapPath("~/img/logo-soloverde.png");
                
                if (!string.IsNullOrEmpty(logoPath) && System.IO.File.Exists(logoPath))
                {
                    byte[] imageBytes = System.IO.File.ReadAllBytes(logoPath);
                    return Convert.ToBase64String(imageBytes);
                }
                
                System.Diagnostics.Debug.WriteLine("No se pudo cargar el logo desde el archivo");
                return string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error cargando logo Base64: {ex.Message}");
                return string.Empty;
            }
        }

        private string GenerarCuerpoCorreo(int tipoCorreo, Account_Usuario usuario, string enlaceSeguro = "")
        {
            string body = "";
            string nombreCompleto = $"{usuario.Accusu_Nombre} {usuario.Accusu_Apel_Pater} {usuario.Accusu_Apel_Mater}".Trim();
            
            // Obtener logo embebido en Base64
            string logoBase64 = GetLogoBase64();
            string logoSrc = "";
            
            if (!string.IsNullOrEmpty(logoBase64))
            {
                logoSrc = $"data:image/png;base64,{logoBase64}";
                System.Diagnostics.Debug.WriteLine("Logo embebido como Base64 exitosamente");
            }
            else
            {
                // Fallback a URL externa si no se puede cargar Base64
                string baseUrl = GetBaseUrl();
                logoSrc = $"{baseUrl}/img/logo-soloverde.png";
                System.Diagnostics.Debug.WriteLine($"Fallback a URL externa: {logoSrc}");
            }
            
            switch (tipoCorreo)
            {
                case 2: // Nuevo usuario
                    body = $@"
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <meta charset='UTF-8'>
                            <style>
                                body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
                                .container {{ max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
                                .header {{ background-color: #007bff; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; margin: -20px -20px 20px -20px; }}
                                .logo {{ max-width: 150px; height: auto; margin-bottom: 15px; background-color: white; padding: 10px; border-radius: 8px; }}
                                .password-box {{ background-color: #f8f9fa; border: 2px solid #28a745; padding: 15px; border-radius: 5px; text-align: center; margin: 20px 0; }}
                                .password {{ font-size: 18px; font-weight: bold; color: #28a745; letter-spacing: 2px; }}
                                .footer {{ margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6; text-align: center; color: #6c757d; font-size: 12px; }}
                            </style>
                        </head>
                        <body>
                            <div class='container'>
                                <div class='header'>
                                    <img src='{logoSrc}' alt='SOLOVERDE S.A.' class='logo' />
                                    <h1>🎉 ¡Bienvenido al Ecosistema de SOLOVERDE S.A.!</h1>
                                </div>
                                <h2>Hola {nombreCompleto},</h2>
                                <p>Se ha creado exitosamente su cuenta de usuario en el <strong>Ecosistema de SOLOVERDE S.A.</strong>.</p>
                                <p>Sus credenciales de acceso son las siguientes:</p>
                                <p><strong>Usuario:</strong> {usuario.Accusu_Email}</p>
                                <div class='password-box'>
                                    <p><strong>🔐 Configurar Contraseña:</strong></p>
                                    <p>Para activar su cuenta, debe establecer su contraseña personal haciendo clic en el siguiente enlace:</p>
                                    <a href='{enlaceSeguro}' style='display: inline-block; background-color: #28a745; color: white; padding: 12px 24px; text-decoration: none; border-radius: 5px; font-weight: bold; margin: 10px 0;'>🔑 Establecer mi Contraseña</a>
                                </div>
                                <p><strong>⚠️ Importante:</strong> Este enlace es válido por 24 horas y solo puede usarse una vez por seguridad.</p>
                                <p>Si tiene alguna consulta, no dude en contactarnos.</p>
                                <br>
                                <p>Saludos cordiales,<br><strong>Equipo de Administración</strong></p>
                                <div class='footer'>
                                    <p>Este es un correo automático, por favor no responda a este mensaje.</p>
                                    <p>© {DateTime.Now.Year} Sistema de Gestión Administrativa. Todos los derechos reservados.</p>
                                </div>
                            </div>
                        </body>
                        </html>";
                    break;
                    
                case 3: // Reset de clave
                    body = $@"
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <meta charset='UTF-8'>
                            <style>
                                body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
                                .container {{ max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
                                .header {{ background-color: #ffc107; color: #212529; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; margin: -20px -20px 20px -20px; }}
                                .logo {{ max-width: 150px; height: auto; margin-bottom: 15px; background-color: white; padding: 10px; border-radius: 8px; }}
                                .password-box {{ background-color: #fff3cd; border: 2px solid #ffc107; padding: 15px; border-radius: 5px; text-align: center; margin: 20px 0; }}
                                .password {{ font-size: 18px; font-weight: bold; color: #856404; letter-spacing: 2px; }}
                                .warning {{ background-color: #f8d7da; border-left: 4px solid #dc3545; padding: 10px; margin: 20px 0; color: #721c24; }}
                                .footer {{ margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6; text-align: center; color: #6c757d; font-size: 12px; }}
                            </style>
                        </head>
                        <body>
                            <div class='container'>
                                <div class='header'>
                                    <img src='{logoSrc}' alt='SOLOVERDE S.A.' class='logo' />
                                    <h1>🔑 Reset de Clave</h1>
                                </div>
                                <h2>Hola {nombreCompleto},</h2>
                                <p>Su clave de acceso al <strong>Ecosistema de SOLOVERDE S.A.</strong> ha sido reseteada por un administrador.</p>
                                <p><strong>Usuario:</strong> {usuario.Accusu_Email}</p>
                                <div class='password-box'>
                                    <p><strong>🔐 Cambiar Contraseña:</strong></p>
                                    <p>Para establecer su nueva contraseña, haga clic en el siguiente enlace seguro:</p>
                                    <a href='{enlaceSeguro}' style='display: inline-block; background-color: #dc3545; color: white; padding: 12px 24px; text-decoration: none; border-radius: 5px; font-weight: bold; margin: 10px 0;'>🔑 Cambiar mi Contraseña</a>
                                </div>
                                <div class='warning'>
                                    <strong>⚠️ Importante:</strong> Este enlace es válido por 24 horas y solo puede usarse una vez por seguridad.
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
                    break;
                    
                case 4: // Confirmación de cambio de clave
                    body = $@"
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <meta charset='UTF-8'>
                            <style>
                                body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
                                .container {{ max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
                                .header {{ background-color: #28a745; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; margin: -20px -20px 20px -20px; }}
                                .logo {{ max-width: 150px; height: auto; margin-bottom: 15px; background-color: white; padding: 10px; border-radius: 8px; }}
                                .success-box {{ background-color: #d4edda; border: 2px solid #28a745; padding: 15px; border-radius: 5px; text-align: center; margin: 20px 0; }}
                                .info-box {{ background-color: #d1ecf1; border-left: 4px solid #17a2b8; padding: 10px; margin: 20px 0; color: #0c5460; }}
                                .footer {{ margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6; text-align: center; color: #6c757d; font-size: 12px; }}
                            </style>
                        </head>
                        <body>
                            <div class='container'>
                                <div class='header'>
                                    <img src='{logoSrc}' alt='SOLOVERDE S.A.' class='logo' />
                                    <h1>✅ Cambio de Clave Exitoso</h1>
                                </div>
                                <h2>Hola {nombreCompleto},</h2>
                                <p>Le confirmamos que su clave de acceso al <strong>Ecosistema de SOLOVERDE S.A.</strong> ha sido cambiada exitosamente.</p>
                                
                                <div class='success-box'>
                                    <p><strong>✅ Su nueva clave ha sido establecida correctamente</strong></p>
                                </div>

                                <div class='info-box'>
                                    <strong>📧 Usuario:</strong> {usuario.Accusu_Email}<br>
                                    <strong>📅 Fecha y hora del cambio:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}
                                </div>
                                
                                <p>Ahora puede utilizar su nueva clave para acceder a los sistemas de SOLOVERDE S.A. a los cuales se le ha otorgado acceso.</p>
                                
                                <div class='info-box'>
                                    <strong>🔒 Recomendaciones de seguridad:</strong>
                                    <ul style='margin-left: 20px;'>
                                        <li>No comparta su clave con terceros</li>
                                        <li>Use una clave única para este sistema</li>
                                        <li>Cambie su clave periódicamente</li>
                                    </ul>
                                </div>
                                
                                <div class='info-box' style='background-color: #fff3cd; border-left-color: #ffc107; color: #856404;'>
                                    <strong>⚠️ Importante:</strong> Si usted NO realizó este cambio, contacte inmediatamente al administrador del sistema.
                                </div>
                                
                                <p>Si tiene alguna consulta, no dude en contactarnos.</p>
                                <br>
                                <p>Saludos cordiales,<br><strong>Equipo de Administración</strong></p>
                                <div class='footer'>
                                    <p>Este es un correo automático, por favor no responda a este mensaje.</p>
                                    <p>© {DateTime.Now.Year} Sistema de Gestión Administrativa. Todos los derechos reservados.</p>
                                </div>
                            </div>
                        </body>
                        </html>";
                    break;
                    
                case 5: // Establecer contraseña inicial (usuario nuevo)
                    body = $@"
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <meta charset='UTF-8'>
                            <style>
                                body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
                                .container {{ max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
                                .header {{ background-color: #007bff; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; margin: -20px -20px 20px -20px; }}
                                .logo {{ max-width: 150px; height: auto; margin-bottom: 15px; background-color: white; padding: 10px; border-radius: 8px; }}
                                .welcome-box {{ background-color: #d1ecf1; border: 2px solid #007bff; padding: 15px; border-radius: 5px; text-align: center; margin: 20px 0; }}
                                .link-box {{ background-color: #fff3cd; border: 2px solid #ffc107; padding: 15px; border-radius: 5px; text-align: center; margin: 20px 0; }}
                                .btn {{ display: inline-block; padding: 12px 30px; background-color: #007bff; color: white; text-decoration: none; border-radius: 5px; font-weight: bold; margin: 10px 0; }}
                                .btn:hover {{ background-color: #0056b3; }}
                                .info-box {{ background-color: #e2e3e5; border-left: 4px solid #6c757d; padding: 10px; margin: 20px 0; color: #495057; }}
                                .footer {{ margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6; text-align: center; color: #6c757d; font-size: 12px; }}
                            </style>
                        </head>
                        <body>
                            <div class='container'>
                                <div class='header'>
                                    <img src='{logoSrc}' alt='SOLOVERDE S.A.' class='logo' />
                                    <h1>🎉 ¡Bienvenido al Ecosistema SOLOVERDE!</h1>
                                </div>
                                <h2>Hola {nombreCompleto},</h2>
                                
                                <div class='welcome-box'>
                                    <h3>🌟 Su cuenta ha sido creada exitosamente</h3>
                                    <p><strong>Email de usuario:</strong> {usuario.Accusu_Email}</p>
                                </div>
                                
                                <p>Para completar la configuración de su cuenta, debe establecer su contraseña personal.</p>
                                
                                <div class='link-box'>
                                    <p><strong>🔑 Establezca su contraseña haciendo clic en el siguiente enlace:</strong></p>
                                    <a href='{enlaceSeguro}' class='btn'>Establecer Mi Contraseña</a>
                                    <p><small>Este enlace es válido por 24 horas</small></p>
                                </div>
                                
                                <div class='info-box'>
                                    <strong>ℹ️ Información importante:</strong>
                                    <ul style='margin-left: 20px;'>
                                        <li>Una vez establecida su contraseña, podrá acceder a todos los sistemas del ecosistema SOLOVERDE</li>
                                        <li>Su contraseña debe tener al menos 8 caracteres</li>
                                        <li>Incluya mayúsculas, minúsculas, números y símbolos para mayor seguridad</li>
                                        <li>Guarde su contraseña en un lugar seguro</li>
                                    </ul>
                                </div>
                                
                                <div class='info-box' style='background-color: #fff3cd; border-left-color: #ffc107; color: #856404;'>
                                    <strong>🔒 Seguridad:</strong> Si usted NO solicitó esta cuenta, contacte inmediatamente al administrador del sistema.
                                </div>
                                
                                <p>Una vez establecida su contraseña, recibirá un correo de confirmación.</p>
                                <p>Si tiene alguna consulta, no dude en contactarnos.</p>
                                <br>
                                <p>Saludos cordiales,<br><strong>Equipo de Administración SOLOVERDE</strong></p>
                                <div class='footer'>
                                    <p>Este es un correo automático, por favor no responda a este mensaje.</p>
                                    <p>© {DateTime.Now.Year} Sistema de Gestión Administrativa. Todos los derechos reservados.</p>
                                </div>
                            </div>
                        </body>
                        </html>";
                    break;
                    
                case 6: // Restablecer contraseña (usuario existente)
                    body = $@"
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <meta charset='UTF-8'>
                            <style>
                                body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
                                .container {{ max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
                                .header {{ background-color: #dc3545; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; margin: -20px -20px 20px -20px; }}
                                .logo {{ max-width: 150px; height: auto; margin-bottom: 15px; background-color: white; padding: 10px; border-radius: 8px; }}
                                .reset-box {{ background-color: #f8d7da; border: 2px solid #dc3545; padding: 15px; border-radius: 5px; text-align: center; margin: 20px 0; }}
                                .link-box {{ background-color: #fff3cd; border: 2px solid #ffc107; padding: 15px; border-radius: 5px; text-align: center; margin: 20px 0; }}
                                .btn {{ display: inline-block; padding: 12px 30px; background-color: #dc3545; color: white; text-decoration: none; border-radius: 5px; font-weight: bold; margin: 10px 0; }}
                                .btn:hover {{ background-color: #c82333; }}
                                .warning {{ background-color: #f8d7da; border-left: 4px solid #dc3545; padding: 10px; margin: 20px 0; color: #721c24; }}
                                .info-box {{ background-color: #e2e3e5; border-left: 4px solid #6c757d; padding: 10px; margin: 20px 0; color: #495057; }}
                                .footer {{ margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6; text-align: center; color: #6c757d; font-size: 12px; }}
                            </style>
                        </head>
                        <body>
                            <div class='container'>
                                <div class='header'>
                                    <img src='{logoSrc}' alt='SOLOVERDE S.A.' class='logo' />
                                    <h1>🔓 Restablecimiento de Contraseña</h1>
                                </div>
                                <h2>Hola {nombreCompleto},</h2>
                                
                                <div class='reset-box'>
                                    <h3>🔑 Se ha solicitado restablecer su contraseña</h3>
                                    <p><strong>Usuario:</strong> {usuario.Accusu_Email}</p>
                                    <p><strong>Fecha:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
                                </div>
                                
                                <p>Para establecer una nueva contraseña para su cuenta del <strong>Ecosistema SOLOVERDE S.A.</strong>, haga clic en el siguiente enlace:</p>
                                
                                <div class='link-box'>
                                    <p><strong>🔑 Restablecer mi contraseña:</strong></p>
                                    <a href='{enlaceSeguro}' class='btn'>Cambiar Mi Contraseña</a>
                                    <p><small>Este enlace es válido por 24 horas</small></p>
                                </div>
                                
                                <div class='info-box'>
                                    <strong>📋 Requisitos de contraseña:</strong>
                                    <ul style='margin-left: 20px;'>
                                        <li>Mínimo 8 caracteres</li>
                                        <li>Debe contener letras y números</li>
                                        <li>Se recomiendan mayúsculas y minúsculas</li>
                                    </ul>
                                </div>
                                
                                <div class='warning'>
                                    <strong>⚠️ Importante:</strong> Si usted NO solicitó este restablecimiento, ignore este correo y contacte inmediatamente al administrador del sistema.
                                </div>
                                
                                <div class='warning'>
                                    <strong>🔒 Seguridad:</strong> Nunca comparta este enlace con terceros. Es personal e intransferible.
                                </div>
                                
                                <p>Una vez establecida su nueva contraseña, recibirá un correo de confirmación.</p>
                                <p>Si tiene alguna consulta, no dude en contactarnos.</p>
                                <br>
                                <p>Saludos cordiales,<br><strong>Equipo de Administración SOLOVERDE</strong></p>
                                <div class='footer'>
                                    <p>Este es un correo automático, por favor no responda a este mensaje.</p>
                                    <p>© {DateTime.Now.Year} Sistema de Gestión Administrativa. Todos los derechos reservados.</p>
                                </div>
                            </div>
                        </body>
                        </html>";
                    break;
                    
                default:
                    body = $@"
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <meta charset='UTF-8'>
                            <style>
                                body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
                                .container {{ max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
                                .header {{ background-color: #17a2b8; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; margin: -20px -20px 20px -20px; }}
                                .footer {{ margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6; text-align: center; color: #6c757d; font-size: 12px; }}
                            </style>
                        </head>
                        <body>
                            <div class='container'>
                                <div class='header'>
                                    <h1>📧 Notificación del Sistema</h1>
                                </div>
                                <h2>Hola {nombreCompleto},</h2>
                                <p>Se ha realizado una actualización en su cuenta para el <strong>Ecosistema de SOLOVERDE S.A.</strong>.</p>
                                <p>Si tiene alguna consulta, no dude en contactarnos.</p>
                                <br>
                                <p>Saludos cordiales,<br><strong>Equipo de Administración</strong></p>
                                <div class='footer'>
                                    <p>Este es un correo automático, por favor no responda a este mensaje.</p>
                                    <p>© {DateTime.Now.Year} Sistema de Gestión Administrativa. Todos los derechos reservados.</p>
                                </div>
                            </div>
                        </body>
                        </html>";
                    break;
            }
            
            return body;
        }
    }
}