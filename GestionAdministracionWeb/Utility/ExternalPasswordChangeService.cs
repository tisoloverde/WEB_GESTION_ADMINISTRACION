using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Caching;
using GestionAdministracionWeb.Models;

namespace GestionAdministracionWeb.Utility
{
    public class ExternalPasswordChangeService
    {
        private const string CACHE_KEY_PREFIX = "PWD_TOKEN_";
        
        // Mantener el diccionario estático como respaldo
        private static readonly Dictionary<string, PasswordChangeToken> _activeTokens = new Dictionary<string, PasswordChangeToken>();

        public bool ValidateApiKey(string apiKey, string origin = null)
        {
            try
            {
                var configApiKey = ConfigurationManager.AppSettings["ExternalApiKey"];
                var isEnabled = bool.Parse(ConfigurationManager.AppSettings["ExternalApiEnabled"] ?? "false");
                var allowedOrigins = ConfigurationManager.AppSettings["AllowedOrigins"]?.Split(',') ?? new string[0];

                if (!isEnabled)
                {
                    System.Diagnostics.Debug.WriteLine("API Externa deshabilitada");
                    return false;
                }

                if (string.IsNullOrEmpty(configApiKey) || configApiKey != apiKey)
                {
                    System.Diagnostics.Debug.WriteLine("API Key inválida");
                    return false;
                }

                if (!string.IsNullOrEmpty(origin))
                {
                    bool originAllowed = allowedOrigins.Any(allowed => 
                        origin.IndexOf(allowed, StringComparison.OrdinalIgnoreCase) >= 0);
                    
                    if (!originAllowed)
                    {
                        System.Diagnostics.Debug.WriteLine($"Origen no permitido: {origin}");
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error validando API Key: {ex.Message}");
                return false;
            }
        }

        public string GenerateSecureToken(ExternalPasswordChangeRequest request)
        {
            try
            {
                var tokenId = Guid.NewGuid().ToString("N");
                var expirationMinutes = int.Parse(ConfigurationManager.AppSettings["TokenExpirationMinutes"] ?? "1440"); // 24 horas por defecto
                
                var token = new PasswordChangeToken
                {
                    TokenId = tokenId,
                    UserEmail = request.UserEmail,
                    UserId = request.UserId,
                    UserRut = request.UserRut,
                    OriginSystem = request.OriginSystem,
                    RedirectUrl = request.RedirectUrl,
                    CreatedAt = DateTime.Now,
                    ExpiresAt = DateTime.Now.AddMinutes(expirationMinutes),
                    IsUsed = false,
                    RequestId = request.RequestId ?? Guid.NewGuid().ToString("N")
                };

                // Limpiar tokens expirados
                CleanExpiredTokens();

                // Almacenar token en memoria y cache
                _activeTokens[tokenId] = token;
                StoreTokenInCache(tokenId, token);

                System.Diagnostics.Debug.WriteLine($"Token generado: {tokenId} para {request.UserEmail}");
                return tokenId;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error generando token: {ex.Message}");
                return null;
            }
        }

        public PasswordChangeToken ValidateToken(string tokenId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== ValidateToken - Validando token: {tokenId} ===");
                
                if (string.IsNullOrEmpty(tokenId))
                {
                    System.Diagnostics.Debug.WriteLine("Token está vacío o es null");
                    return null;
                }

                PasswordChangeToken token = null;
                
                // Buscar primero en memoria
                if (_activeTokens.ContainsKey(tokenId))
                {
                    token = _activeTokens[tokenId];
                    System.Diagnostics.Debug.WriteLine($"Token encontrado en memoria");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Token no encontrado en _activeTokens. Tokens activos: {_activeTokens.Count}");
                    
                    // Buscar en cache
                    token = GetTokenFromCache(tokenId);
                    if (token != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"Token recuperado desde cache, restaurando a memoria");
                        _activeTokens[tokenId] = token;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Token no encontrado ni en memoria ni en cache");
                        foreach (var key in _activeTokens.Keys)
                        {
                            System.Diagnostics.Debug.WriteLine($"  Token en memoria: {key}");
                        }
                        return null;
                    }
                }
                System.Diagnostics.Debug.WriteLine($"Token encontrado - Usuario: {token.UserEmail}, Usado: {token.IsUsed}, Expira: {token.ExpiresAt}");

                if (token.IsUsed)
                {
                    System.Diagnostics.Debug.WriteLine($"Token ya utilizado: {tokenId}");
                    return null;
                }

                if (token.ExpiresAt < DateTime.Now)
                {
                    System.Diagnostics.Debug.WriteLine($"Token expirado: {tokenId} - Expiró: {token.ExpiresAt}, Ahora: {DateTime.Now}");
                    _activeTokens.Remove(tokenId);
                    return null;
                }

                System.Diagnostics.Debug.WriteLine($"Token válido: {tokenId}");
                return token;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error validando token: {ex.Message}");
                return null;
            }
        }

        public bool MarkTokenAsUsed(string tokenId)
        {
            try
            {
                var token = GetTokenFromCache(tokenId);
                if (token == null && _activeTokens.ContainsKey(tokenId))
                {
                    token = _activeTokens[tokenId];
                }
                
                if (token != null)
                {
                    token.IsUsed = true;
                    _activeTokens[tokenId] = token;
                    StoreTokenInCache(tokenId, token);
                    System.Diagnostics.Debug.WriteLine($"Token marcado como usado: {tokenId}");
                    return true;
                }
                
                System.Diagnostics.Debug.WriteLine($"Token no encontrado para marcar como usado: {tokenId}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error marcando token como usado: {ex.Message}");
                return false;
            }
        }

        public void CleanExpiredTokens()
        {
            try
            {
                var expiredTokens = _activeTokens.Where(t => t.Value.ExpiresAt < DateTime.Now || t.Value.IsUsed).ToList();
                
                foreach (var expired in expiredTokens)
                {
                    _activeTokens.Remove(expired.Key);
                }

                if (expiredTokens.Any())
                {
                    System.Diagnostics.Debug.WriteLine($"Tokens expirados limpiados: {expiredTokens.Count}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error limpiando tokens: {ex.Message}");
            }
        }

        public string GeneratePasswordHash(string password, string salt = null)
        {
            try
            {
                if (string.IsNullOrEmpty(salt))
                    salt = GenerateSalt();

                using (var sha256 = SHA256.Create())
                {
                    var saltedPassword = salt + password;
                    var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
                    return Convert.ToBase64String(hashedBytes);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error generando hash: {ex.Message}");
                throw;
            }
        }

        private string GenerateSalt()
        {
            var bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes);
        }

        private void StoreTokenInCache(string tokenId, PasswordChangeToken token)
        {
            try
            {
                if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Cache != null)
                {
                    var cacheKey = CACHE_KEY_PREFIX + tokenId;
                    System.Web.HttpContext.Current.Cache.Insert(
                        cacheKey, 
                        token, 
                        null, 
                        token.ExpiresAt, 
                        TimeSpan.Zero
                    );
                    System.Diagnostics.Debug.WriteLine($"Token almacenado en cache: {cacheKey}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error almacenando token en cache: {ex.Message}");
            }
        }

        private PasswordChangeToken GetTokenFromCache(string tokenId)
        {
            try
            {
                if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Cache != null)
                {
                    var cacheKey = CACHE_KEY_PREFIX + tokenId;
                    var token = System.Web.HttpContext.Current.Cache.Get(cacheKey) as PasswordChangeToken;
                    if (token != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"Token recuperado desde cache: {cacheKey}");
                    }
                    return token;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error recuperando token desde cache: {ex.Message}");
            }
            return null;
        }
    }
}