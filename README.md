# Directorio (Prueba Técnica)

Solución para Visual Studio 2022 o 2026 con:

- **Backend:** ASP.NET Core Web API (.NET 6)  
- **Patrón:** Repository Design Pattern  
- **DB embebida:** SQLite (archivo local `directorio.db`)  
- **Frontend:** WPF (.NET 6) cliente para alta de personas  
- **Pruebas:** Postman (colección incluida)

---

## 1) Estructura

```
Directorio.sln
src/
  Directorio.Domain/           Modelos + contratos (interfaces)
  Directorio.Infrastructure/   EF Core + repositorios (SQLite)
  Directorio.Api/              API REST + servicios de negocio
  Directorio.Client.Wpf/       Cliente WPF (registro de usuarios)
postman/
  Directorio.postman_collection.json
```

---

## 2) API (Directorio.Api)

### Endpoints

- `GET    /api/personas`
- `GET    /api/personas/{identificacion}`
- `POST   /api/personas`
- `DELETE /api/personas/{identificacion}`  *(borra también facturas por cascade)*

- `GET    /api/facturas/{identificacionPersona}`
- `POST   /api/facturas/{identificacionPersona}`

### Notas

- Los campos requeridos en **Persona** son: `Nombre`, `ApellidoPaterno`, `Identificacion`.  
  `ApellidoMaterno` es opcional.
- Se usa `EnsureCreated()` en el arranque para evitar pasos extra.  
- El logger se imprime en consola (Output/Terminal al correr desde Visual Studio).

---

## 3) WPF (Directorio.Client.Wpf)

El cliente implementa un formulario sencillo para registrar personas.

- Validación reactiva: muestra errores mientras escribes (sin esperar a enviar).
- Configuración de API en `src/Directorio.Client.Wpf/appsettings.json`

```json
{
  "Api": {
    "BaseUrl": "https://localhost:7071/"
  }
}
```

---

## 4) Cómo correr

1. Abre `Directorio.sln` en Visual Studio 2022 o 2026.
2. Establece **Directorio.Api** como proyecto de inicio y ejecuta (F5).  
   Se abrirá Swagger en `https://localhost:7071/swagger`.
3. En otra instancia (o cambiando Startup Project), ejecuta **Directorio.Client.Wpf**.
4. Registra una persona. Si el API no está corriendo, el cliente te lo indicará.

---

## 5) Postman

Importa `postman/Directorio.postman_collection.json` en Postman.

> Tip: si usas HTTPS con certificado dev, puede que Postman te pida desactivar la validación SSL para localhost.

---

## 6) Consideraciones

- `Identificacion` es **única** (índice único en DB).
- Al eliminar una persona, EF Core elimina sus facturas por **cascade**.
