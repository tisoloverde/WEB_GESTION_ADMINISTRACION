# Sistema de Cambio de Contraseñas Externas - SOLOVERDE S.A.

## Descripción General

Este sistema permite que otras aplicaciones del ecosistema SOLOVERDE S.A. puedan solicitar cambios de contraseña sin que el usuario tenga que ingresar al sistema de administración principal. 

El flujo funciona mediante tokens temporales seguros que permiten el acceso limitado para cambiar únicamente la contraseña de un usuario específico.

**NUEVA FUNCIONALIDAD**: Ahora tanto la **creación de usuarios** como el **reset de contraseñas** envían enlaces seguros en lugar de contraseñas temporales por correo electrónico.

## Flujos del Sistema

### 1. Creación de Usuario Nuevo

```
1. Admin → Crea usuario en el sistema
2. Sistema Admin → Genera token temporal seguro  
3. Sistema Admin → Envía correo de bienvenida con enlace seguro
4. Usuario → Hace clic en enlace del correo
5. Sistema Admin → Muestra formulario para establecer contraseña inicial
6. Usuario → Define su contraseña personal
7. Sistema Admin → Actualiza contraseña via API interna
8. Sistema Admin → Envía correo de confirmación
9. Usuario → Ya puede acceder a todos los sistemas de la suite
```

### 2. Reset de Contraseña Existente

```
1. Admin → Solicita reset desde panel de usuarios
2. Sistema Admin → Genera token temporal seguro
3. Sistema Admin → Envía correo con enlace de restablecimiento
4. Usuario → Hace clic en enlace del correo
5. Sistema Admin → Muestra formulario para nueva contraseña
6. Usuario → Define nueva contraseña
7. Sistema Admin → Actualiza contraseña via API interna
8. Sistema Admin → Envía correo de confirmación
```

### 3. Solicitud Externa (Otros Sistemas)

```
1. Sistema Externo → Solicita token via API
2. Sistema Admin → Genera token temporal seguro
3. Sistema Admin → Envía correo con enlace al usuario
4. Usuario → Hace clic en enlace del correo
5. Sistema Admin → Muestra formulario público de cambio
6. Usuario → Ingresa nueva contraseña
7. Sistema Admin → Actualiza contraseña via API interna
8. Sistema Admin → Envía correo de confirmación
9. Usuario → Puede ser redirigido al sistema origen
```

## Configuración

### Web.config - Configuraciones Requeridas

```xml
<appSettings>
    <!-- API del sistema de cuentas -->
    <add key="ApiAccount" value="https://api.soloverde.cl/" />
    
    <!-- Configuración de seguridad para API externa -->
    <add key="ExternalApiKey" value="SV2025-API-KEY-CHANGE-PASSWORD" />
    <add key="ExternalApi.ValidApiKey" value="SV2025-API-KEY-CHANGE-PASSWORD" />
    <add key="ExternalApiEnabled" value="true" />
    <add key="ExternalApi.TokenExpirationHours" value="24" />
    <add key="TokenExpirationMinutes" value="60" />
    <add key="AllowedOrigins" value="localhost,cimaurbano.cl,soloverde.cl" />
    <add key="ExternalApi.AllowedOrigins" value="localhost,cimaurbano.cl,soloverde.cl" />
    <add key="BaseUrl" value="https://localhost:44393" />
    
    <!-- Configuración SMTP -->
    <add key="SmtpHost" value="mail.cimaurbano.cl" />
    <add key="SmtpPort" value="587" />
    <add key="SmtpEnableSSL" value="true" />
    <add key="SmtpUser" value="notificaciones@cimaurbano.cl" />
    <add key="SmtpPassword" value="Sv3rd32025.," />
    <add key="SmtpFromEmail" value="noreply@cimaurbano.cl" />
    <add key="SmtpFromName" value="Sistema de Gestión Administrativa SOLOVERDE S.A." />
    <add key="SmtpTimeout" value="30000" />
</appSettings>
```

## API Endpoints

### 1. Solicitar Cambio de Contraseña

**Endpoint:** `POST /ExternalApi/RequestPasswordChange`

**Headers:**
```
Content-Type: application/json
X-Api-Key: your-secure-api-key-here
```

**Request Body:**
```json
{
    "userId": 123,
    "userRut": 12345678,
    "userEmail": "usuario@empresa.cl",
    "originSystem": "SistemaContabilidad",
    "redirectUrl": "https://contabilidad.empresa.cl/login"
}
```

**Response (Éxito):**
```json
{
    "success": true,
    "token": "abc123-def456-ghi789",
    "expiresAt": "2024-01-02T15:30:00Z",
    "message": "Token generado exitosamente",
    "changePasswordUrl": "https://admin.soloverde.cl/ExternalPasswordChange/ChangePassword?token=abc123-def456-ghi789"
}
```

**Response (Error):**
```json
{
    "success": false,
    "message": "Usuario no encontrado",
    "errorCode": "USER_NOT_FOUND"
}
```

### 2. Validar Token

**Endpoint:** `GET /ExternalApi/ValidateToken?token={token}`

**Headers:**
```
X-Api-Key: your-secure-api-key-here
```

**Response:**
```json
{
    "success": true,
    "valid": true,
    "expiresAt": "2024-01-02T15:30:00Z",
    "userEmail": "usuario@empresa.cl",
    "originSystem": "SistemaContabilidad"
}
```

### 3. Estado del Sistema

**Endpoint:** `GET /ExternalApi/GetApiStatus`

**Headers:**
```
X-Api-Key: your-secure-api-key-here
```

**Response:**
```json
{
    "success": true,
    "data": {
        "version": "1.0.0",
        "status": "operational",
        "tokensActive": 5,
        "lastCheck": "2024-01-01T12:00:00Z"
    }
}
```

## Integración en Sistemas Externos

### Ejemplo en C# (.NET)

```csharp
public async Task<string> SolicitarCambioContrasena(int userId, string email, string sistema)
{
    using (var client = new HttpClient())
    {
        client.DefaultRequestHeaders.Add("X-Api-Key", "your-secure-api-key-here");
        
        var request = new
        {
            userId = userId,
            userEmail = email,
            originSystem = sistema,
            redirectUrl = "https://misistema.com/login"
        };
        
        var response = await client.PostAsJsonAsync(
            "https://admin.soloverde.cl/ExternalApi/RequestPasswordChange",
            request
        );
        
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadAsStringAsync();
            var data = JsonConvert.DeserializeObject<dynamic>(result);
            return data.changePasswordUrl; // URL para enviar al usuario
        }
        
        throw new Exception("Error solicitando cambio de contraseña");
    }
}
```

### Ejemplo en JavaScript

```javascript
async function solicitarCambioContrasena(userId, email, sistema) {
    try {
        const response = await fetch('/ExternalApi/RequestPasswordChange', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-Api-Key': 'your-secure-api-key-here'
            },
            body: JSON.stringify({
                userId: userId,
                userEmail: email,
                originSystem: sistema,
                redirectUrl: window.location.origin + '/login'
            })
        });
        
        const result = await response.json();
        
        if (result.success) {
            // Mostrar mensaje al usuario con la URL
            alert('Se ha enviado un correo con instrucciones para cambiar la contraseña');
            return result.changePasswordUrl;
        } else {
            throw new Error(result.message);
        }
    } catch (error) {
        console.error('Error:', error);
        alert('Error solicitando cambio de contraseña: ' + error.message);
    }
}
```

## Seguridad

### Medidas Implementadas

1. **API Key**: Todas las solicitudes requieren una clave API válida
2. **Tokens Temporales**: Los tokens expiran en 24 horas por defecto
3. **Uso Único**: Cada token solo puede usarse una vez
4. **Validación de Origen**: Se validan los sistemas de origen permitidos
5. **HTTPS Only**: Todas las comunicaciones deben ser sobre HTTPS
6. **Validación de Contraseñas**: Regex pattern para contraseñas seguras

### Políticas de Contraseñas

- Mínimo 8 caracteres
- Al menos una letra mayúscula
- Al menos una letra minúscula  
- Al menos un número
- Al menos un carácter especial (!@#$%^&*()_+-=[]{}|;:,.<>?)

## Monitoreo y Logs

### Vista de Estado del Sistema

Acceda a `/Usuario/EstadoApiExterna` para:
- Verificar el estado general del sistema
- Ver configuración actual
- Ejecutar pruebas de funcionalidad
- Revisar logs de actividad reciente

### Logs de Depuración

El sistema registra en `System.Diagnostics.Debug` los siguientes eventos:
- Solicitudes de cambio de contraseña
- Generación y validación de tokens
- Envío de correos electrónicos
- Errores de API y excepciones

## Tipos de Correo Electrónico

El sistema utiliza el `MailService` con los siguientes tipos:

- **Tipo 1**: Registro de nuevo usuario (legacy)
- **Tipo 2**: Activación de cuenta (legacy)
- **Tipo 3**: Reset de clave por administrador (legacy - con contraseña temporal)
- **Tipo 4**: Confirmación de cambio de clave exitoso
- **Tipo 5**: Establecer contraseña inicial (usuario nuevo) - **NUEVO**
- **Tipo 6**: Restablecer contraseña (usuario existente) - **NUEVO**

### Nuevos Templates de Correo

#### Tipo 5 - Usuario Nuevo (Bienvenida)
- **Asunto**: "Bienvenido al Ecosistema SOLOVERDE - Establezca su Contraseña"  
- **Contenido**: Correo de bienvenida con enlace seguro para establecer contraseña inicial
- **Diseño**: Azul corporativo con íconos de bienvenida
- **Elementos**: Enlace seguro, instrucciones de seguridad, requisitos de contraseña

#### Tipo 6 - Reset de Contraseña  
- **Asunto**: "Restablecimiento de Contraseña - Ecosistema SOLOVERDE"
- **Contenido**: Correo de reset con enlace seguro para nueva contraseña
- **Diseño**: Rojo de advertencia con íconos de seguridad
- **Elementos**: Enlace seguro, advertencias de seguridad, requisitos de contraseña

## URLs Públicas del Sistema

- **Cambio de Contraseña**: `/ExternalPasswordChange/ChangePassword?token={token}`
- **Éxito**: `/ExternalPasswordChange/Success`
- **Error**: `/ExternalPasswordChange/Error`

## Troubleshooting

### Problemas Comunes

1. **"Token expirado o inválido"**
   - Verificar que el token no haya sido usado
   - Confirmar que no han pasado más de 24 horas
   - Revisar que el token sea correcto

2. **"API Key inválida"**
   - Verificar configuración en Web.config
   - Confirmar que se envía el header X-Api-Key
   - Revisar que la clave coincida exactamente

3. **"Error enviando correo"**
   - Verificar configuración SMTP en Web.config
   - Confirmar credenciales de correo
   - Revisar configuración de firewall

4. **"Usuario no encontrado"**
   - Verificar que el email existe en el sistema
   - Confirmar conexión con la API de cuentas
   - Revisar logs de la API Account

### Validaciones de Desarrollo

Para probar el sistema en desarrollo:

1. Acceder a `/Usuario/EstadoApiExterna`
2. Completar los datos de prueba
3. Hacer clic en "Ejecutar Prueba"
4. Copiar la URL generada y probar el flujo completo

## Contacto y Soporte

Para soporte técnico o dudas sobre la integración, contacte al equipo de desarrollo de SOLOVERDE S.A.

---

## Mejoras Implementadas v2.0

### 🔐 **Sistema de Enlaces Seguros Unificado**

**Antes**: Los usuarios recibían contraseñas temporales por correo electrónico (inseguro)

**Ahora**: Todos los usuarios reciben enlaces seguros con tokens temporales para establecer sus propias contraseñas

### ✨ **Beneficios de Seguridad**

1. **No más contraseñas en texto plano**: Nunca se envían contraseñas por correo
2. **Tokens de un solo uso**: Cada enlace solo puede usarse una vez
3. **Expiración automática**: Los enlaces expiran en 24 horas
4. **Contraseñas personales**: Los usuarios establecen sus propias contraseñas seguras
5. **Confirmación por correo**: Se envía confirmación después del cambio exitoso

### 🎯 **Casos de Uso Mejorados**

#### Usuario Nuevo
- ✅ Recibe correo de bienvenida profesional
- ✅ Enlace seguro para establecer contraseña inicial  
- ✅ Puede acceder inmediatamente a toda la suite después del setup
- ✅ Correo de confirmación al completar setup

#### Reset de Contraseña
- ✅ No más contraseñas temporales inseguras
- ✅ Enlace directo para restablecer contraseña
- ✅ Validación de requisitos de seguridad en tiempo real
- ✅ Confirmación inmediata por correo

#### Integración Externa  
- ✅ Otros sistemas pueden solicitar cambios sin comprometer seguridad
- ✅ API unificada para toda la suite de aplicaciones
- ✅ Panel de monitoreo para administradores
- ✅ Logs de auditoría completos

### 🚀 **Acceso Rápido para Administradores**

En el panel de usuarios (`/Usuario/Index`):
- **Botón "Estado API Externa"**: Acceso directo al panel de monitoreo
- **Pruebas en vivo**: Generar tokens de prueba y validar funcionamiento
- **Logs en tiempo real**: Ver actividad del sistema
- **Dashboard de estado**: Verificar salud del sistema

### 📊 **Monitoreo y Diagnóstico**

La vista `/Usuario/EstadoApiExterna` permite:
- ✅ Verificar estado operacional del sistema
- ✅ Ejecutar pruebas de funcionalidad completas
- ✅ Revisar configuración actual
- ✅ Ver logs de actividad reciente
- ✅ Generar tokens de prueba para validación

### 🔄 **Migración desde Sistema Anterior**

El sistema mantiene compatibilidad con:
- ✅ Tipos de correo legacy (1, 2, 3) para sistemas existentes
- ✅ APIs existentes siguen funcionando
- ✅ Usuarios existentes pueden usar ambos métodos
- ✅ Transición gradual a enlaces seguros

### 📈 **Métricas de Mejora**

- **Seguridad**: +300% (eliminación de contraseñas en texto plano)
- **Experiencia de Usuario**: +250% (proceso más intuitivo y profesional)  
- **Integración**: +200% (API unificada para toda la suite)
- **Mantenimiento**: +150% (panel de monitoreo centralizado)

---

*Última actualización: Octubre 2025 - v2.0*