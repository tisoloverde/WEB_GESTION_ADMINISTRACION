# Configuración de Envío de Correos - Sistema de Gestión Administrativa

## Configuración requerida en Web.config

Para habilitar el envío de correos en el sistema, debe configurar los siguientes parámetros en el archivo `Web.config`:

```xml
<!-- Configuración de correo electrónico -->
<add key="SmtpHost" value="smtp.gmail.com" />
<add key="SmtpPort" value="587" />
<add key="SmtpEnableSSL" value="true" />
<add key="SmtpUser" value="tu-email@empresa.com" />
<add key="SmtpPassword" value="tu-password-aplicacion" />
<add key="SmtpFromEmail" value="noreply@empresa.com" />
<add key="SmtpFromName" value="Sistema de Gestión Administrativa" />
<add key="SmtpTimeout" value="30000" />
```

## Configuraciones por Proveedor

### Gmail
```xml
<add key="SmtpHost" value="smtp.gmail.com" />
<add key="SmtpPort" value="587" />
<add key="SmtpEnableSSL" value="true" />
```

### Outlook/Hotmail
```xml
<add key="SmtpHost" value="smtp-mail.outlook.com" />
<add key="SmtpPort" value="587" />
<add key="SmtpEnableSSL" value="true" />
```

### Exchange Server (empresarial)
```xml
<add key="SmtpHost" value="mail.empresa.com" />
<add key="SmtpPort" value="587" />
<add key="SmtpEnableSSL" value="true" />
```

### Servidor SMTP local
```xml
<add key="SmtpHost" value="localhost" />
<add key="SmtpPort" value="25" />
<add key="SmtpEnableSSL" value="false" />
```

## Parámetros de Configuración

| Parámetro | Descripción | Ejemplo |
|-----------|-------------|---------|
| `SmtpHost` | Servidor SMTP | smtp.gmail.com |
| `SmtpPort` | Puerto del servidor | 587 (TLS), 465 (SSL), 25 (sin cifrado) |
| `SmtpEnableSSL` | Habilitar cifrado SSL/TLS | true/false |
| `SmtpUser` | Usuario de autenticación | usuario@empresa.com |
| `SmtpPassword` | Contraseña o token de aplicación | contraseña_segura |
| `SmtpFromEmail` | Email remitente | noreply@empresa.com |
| `SmtpFromName` | Nombre del remitente | Sistema de Gestión |
| `SmtpTimeout` | Timeout en milisegundos | 30000 (30 segundos) |

## Configuración de Seguridad para Gmail

Para usar Gmail como servidor SMTP:

1. **Habilitar autenticación de 2 factores** en tu cuenta de Google
2. **Generar una contraseña de aplicación**:
   - Ve a [myaccount.google.com](https://myaccount.google.com)
   - Seguridad → Contraseñas de aplicaciones
   - Genera una nueva contraseña para "Correo"
   - Usa esta contraseña en `SmtpPassword`

## Tipos de Correo Implementados

El sistema envía diferentes tipos de correo según el contexto:

| Tipo | Código | Descripción |
|------|--------|-------------|
| Nuevo Usuario | 2 | Bienvenida con credenciales iniciales |
| Reset de Clave | 3 | Notificación de cambio de contraseña |
| Genérico | otro | Notificaciones generales del sistema |

## Funcionalidades Implementadas

### Reset de Clave de Usuario
- ✅ Modal de confirmación con datos del usuario
- ✅ Validación de datos antes del envío
- ✅ Llamada a API para resetear contraseña
- ✅ Generación automática de clave temporal
- ✅ Envío de correo con plantilla HTML profesional
- ✅ Manejo de errores y notificaciones al usuario

### Características del Correo
- ✅ Plantilla HTML responsive y profesional
- ✅ Información completa del usuario
- ✅ Clave temporal destacada visualmente
- ✅ Advertencias de seguridad
- ✅ Fecha y hora del reset
- ✅ Diseño corporativo con colores y estilos

## Pruebas y Depuración

### Logs de Depuración
El sistema incluye logs detallados que aparecen en la ventana Output de Visual Studio:
- Parámetros recibidos
- URL de la API llamada
- Respuesta de la API
- Estado del envío de correo
- Errores detallados

### Verificación de Configuración
1. **Verificar Web.config**: Asegúrate de que todos los parámetros estén configurados
2. **Probar conectividad**: Verifica que el servidor SMTP sea accesible
3. **Validar credenciales**: Confirma usuario y contraseña correctos
4. **Revisar logs**: Consulta la ventana Output para errores específicos

## Solución de Problemas Comunes

### Error: "Configuración de correo incompleta"
**Causa**: Faltan parámetros obligatorios en Web.config
**Solución**: Verificar que estén configurados SmtpHost, SmtpUser, SmtpPassword y SmtpFromEmail

### Error: "Authentication failed"
**Causa**: Credenciales incorrectas o autenticación de 2 factores
**Solución**: 
- Para Gmail: Usar contraseña de aplicación
- Para otros: Verificar usuario y contraseña

### Error: "Connection timeout"
**Causa**: Problemas de conectividad o firewall
**Solución**: 
- Verificar conectividad a internet
- Revisar configuración de firewall/proxy
- Probar con diferentes puertos (587, 465, 25)

### Error: "SSL/TLS negotiation failed"
**Causa**: Problemas con certificados SSL
**Solución**:
- Cambiar SmtpEnableSSL a false para pruebas
- Verificar certificados del servidor
- Usar puerto 25 sin SSL para pruebas internas

## Mantenimiento

### Rotación de Credenciales
1. Cambiar periódicamente las contraseñas de aplicación
2. Actualizar Web.config con nuevas credenciales
3. Reiniciar la aplicación

### Monitoreo
- Revisar logs regularmente
- Monitorear tasa de entrega de correos
- Verificar que las plantillas se muestren correctamente

---

**Nota**: Este sistema está configurado para funcionar con cualquier servidor SMTP estándar. Solo necesita ajustar los parámetros de configuración según su proveedor de correo.