# 📘 Respuestas al Desafío

## 1. Optimización en sistemas financieros
- Uso de **transacciones ACID** y concurrencia controlada.  
- **Cache distribuida (Redis)** para lecturas frecuentes.  
- Patrones de resiliencia: **CQRS**, *Circuit Breaker*, *Bulkhead*.  
- **Escalabilidad horizontal** con contenedores y balanceadores.  

---

## 2. Seguridad en APIs financieras
- Consultas **parametrizadas** para evitar SQL Injection.  
- Autenticación robusta con **JWT/OAuth2**.  
- Prevención de **CSRF y XSS**, uso obligatorio de **TLS (HTTPS)**.  
- **Rate limiting**, auditoría y gestión segura de secretos (Vault, Key Vault, Secrets Manager).  

---

## 3. Transacciones en sistemas distribuidos
- Patrones: **Two-Phase Commit (2PC)** o **Saga** con compensaciones.  
- Operaciones **idempotentes** y manejo de reintentos con *exponential backoff*.  
- **Dead-letter queues** para errores no recuperables.  

---

## 4. Pruebas unitarias y de integración
- **Unitarias**: validar reglas de negocio (ej. montos positivos).  
- **Integración**: probar flujo completo API ↔ BD.  
- Herramientas: **xUnit/NUnit, Moq, Postman/Newman, Testcontainers**.  
- Pruebas de seguridad: **OWASP ZAP / Burp Suite**.  

---

## 5. Front-end
- Estado global con **Context API/Redux**.  
- Autenticación segura con **JWT en cookies HttpOnly**.  
- **WebSockets/polling** para datos en tiempo real.

# 💰 PrestamosAPP Makers

Aplicación de ejemplo para la **gestión de préstamos bancarios**, construida con:

- **Backend**: ASP.NET Core 8 (API REST)
- **Frontend**: React + Vite + Bootstrap 5
- **Arquitectura**: Separación cliente/servidor, con aproximación a **Clean Architecture** en el backend y **SPA** en el frontend.

---

## ✨ Funcionalidades

### 👤 Usuario
- Registro de solicitud de préstamo (monto y plazo).
- Consulta del estado de sus préstamos:
  - pendiente
  - aprobado
  - rechazado

### 👨‍💼 Administrador
- Visualización de todas las solicitudes.
- Aprobación o rechazo de solicitudes.

## ⚡ Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) v18+
- [npm](https://www.npmjs.com/)

---

## ▶️ Ejecución

### 1. Clonar el repositorio
```bash
git clone https://github.com/tu-usuario/prestamosapp-makers.git
cd PrestamosAPP_Makers

## 🏛️ Arquitectura

Backend → orientación a Clean Architecture / Hexagonal con capas: Dominio, Aplicación, Infraestructura y API.

Frontend → SPA en React con manejo de estado mediante Context API, rutas protegidas y consumo de la API.
