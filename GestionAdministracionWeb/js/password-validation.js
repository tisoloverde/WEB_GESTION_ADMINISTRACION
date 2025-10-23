// Validación de contraseñas para cambio de contraseña externa
$(document).ready(function() {
    console.log('Script de validación cargado');
    
    // Funcionalidad para mostrar/ocultar contraseñas
    $('#showPassword').change(function() {
        var type = this.checked ? 'text' : 'password';
        $('#NewPassword, #ConfirmPassword').attr('type', type);
    });

    // Validación de contraseña con solo letras y números
    function validatePassword(password) {
        if (password.length < 8) return false;
        
        var hasLower = /[a-z]/.test(password);
        var hasUpper = /[A-Z]/.test(password); 
        var hasNumber = /[0-9]/.test(password);
        
        return hasLower && hasUpper && hasNumber;
    }

    // Validar en tiempo real
    function checkPasswords() {
        var password = $('#NewPassword').val();
        var confirm = $('#ConfirmPassword').val();
        var submitBtn = $('#submitBtn');
        
        var passwordValid = validatePassword(password);
        var passwordsMatch = password === confirm && password.length > 0;
        
        // Actualizar clases de validación
        if (password.length > 0) {
            if (passwordValid) {
                $('#NewPassword').removeClass('is-invalid').addClass('is-valid');
                $('.password-requirements small').removeClass('text-danger').addClass('text-success');
            } else {
                $('#NewPassword').removeClass('is-valid').addClass('is-invalid');
                $('.password-requirements small').removeClass('text-success').addClass('text-danger');
            }
        } else {
            $('#NewPassword').removeClass('is-valid is-invalid');
            $('.password-requirements small').removeClass('text-success text-danger').addClass('text-muted');
        }
        
        if (confirm.length > 0) {
            if (passwordsMatch) {
                $('#ConfirmPassword').removeClass('is-invalid').addClass('is-valid');
            } else {
                $('#ConfirmPassword').removeClass('is-valid').addClass('is-invalid');
            }
        } else {
            $('#ConfirmPassword').removeClass('is-valid is-invalid');
        }
        
        // Habilitar/deshabilitar botón de envío
        if (passwordValid && passwordsMatch) {
            submitBtn.prop('disabled', false).removeClass('btn-secondary').addClass('btn-primary');
        } else {
            submitBtn.prop('disabled', true).removeClass('btn-primary').addClass('btn-secondary');
        }
    }

    // Eventos de validación
    $('#NewPassword, #ConfirmPassword').on('input paste keyup', function() {
        checkPasswords();
    });

    // Validación inicial
    checkPasswords();

    // Prevenir envío si no es válido
    $('#passwordForm').on('submit', function(e) {
        var password = $('#NewPassword').val();
        var confirm = $('#ConfirmPassword').val();
        
        if (!validatePassword(password) || password !== confirm) {
            e.preventDefault();
            alert('Por favor, complete todos los campos correctamente antes de enviar.');
            return false;
        }
        
        // Deshabilitar botón para evitar doble envío
        $('#submitBtn').prop('disabled', true).text('Procesando...');
        
        return true;
    });

    // Hacer la función validatePassword global para otros usos
    window.validatePassword = validatePassword;
});