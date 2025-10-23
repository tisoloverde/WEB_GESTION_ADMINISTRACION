using System;
using System.ComponentModel.DataAnnotations;

namespace GestionAdministracionWeb.Models
{
    public class ExternalPasswordChangeRequest
    {
        [Required]
        public string ApiKey { get; set; }
        
        [Required]
        public string UserEmail { get; set; }
        
        public int? UserId { get; set; }
        
        public int? UserRut { get; set; }
        
        [Required]
        public string OriginSystem { get; set; }
        
        public string RedirectUrl { get; set; }
        
        public string RequestId { get; set; }
    }

    public class PasswordChangeForm
    {
        [Required]
        public string Token { get; set; }
        
        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 100 caracteres.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[A-Za-z\d]{8,}$", 
            ErrorMessage = "La contraseña debe contener al menos una letra minúscula, una mayúscula y un número.")]
        public string NewPassword { get; set; }
        
        [Required]
        [Compare("NewPassword", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; }
        
        public string UserEmail { get; set; }
        
        public string OriginSystem { get; set; }
        
        public string RedirectUrl { get; set; }
    }

    public class PasswordChangeToken
    {
        public string TokenId { get; set; }
        public string UserEmail { get; set; }
        public int? UserId { get; set; }
        public int? UserRut { get; set; }
        public string OriginSystem { get; set; }
        public string RedirectUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
        public string RequestId { get; set; }
    }

    public class ExternalApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ChangePasswordUrl { get; set; }
        public string Token { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string RequestId { get; set; }
    }
}