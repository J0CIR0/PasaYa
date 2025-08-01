# 🛒 PasaYa - Sistema de Ventas para Tienda Autónoma

**PasaYa** es un sistema de ventas desarrollado para gestionar eficientemente una tienda autónoma, tanto en su versión física como en su interfaz web. El proyecto fue desarrollado como parte del proceso académico universitario, con el objetivo de simular un entorno completo de ventas que incluya registro de usuarios, administración de productos, carrito de compras, y autenticación para clientes y administradores.

---

## 📁 Estructura del Proyecto

```plaintext
PasaYa
│
├── CapaDatos           # Acceso a la base de datos (ADO.NET)
├── CapaNegocio         # Lógica de negocio y reglas del sistema
├── CapaPresentacion    # Interfaz de usuario (Windows Forms)
└── PasaYaAPI           # API REST para acceso web (ASP.NET Core)
```

---

## 🧠 Tecnologías Utilizadas

- **Lenguaje**: C#
- **Plataforma Desktop**: Windows Forms (.NET Framework 4.7.2)
- **Plataforma Web**: ASP.NET Core Web API (.NET 8)
- **Base de Datos**: SQL Server
- **ORM/API DB**: ADO.NET + Entity Framework Core (para la API)
- **Control de versiones**: Git & GitHub

---

## 🗃️ Base de Datos - Estructura

La base de datos se llama `PasaYa`, y contiene las siguientes tablas principales:

- `Usuarios` – Información personal y credenciales.
- `Categoria` – Agrupación de productos.
- `Presentacion` – Formatos o presentaciones del artículo.
- `Articulos` – Productos en venta.
- `Carritos` – Encabezados de carrito de compra.
- `CarritoDetalles` – Detalles de cada producto en el carrito.

Además, se incluyen varios **procedimientos almacenados** para gestionar CRUDs (Crear, Leer, Actualizar, Eliminar) de cada entidad y para manejar la autenticación.

---

## 📸 Funcionalidades Principales

### 🧑‍💼 Administrador

- Iniciar sesión con correo y contraseña.
- Gestionar productos (artículos).
- Crear, editar o eliminar categorías.
- Crear, editar o eliminar presentaciones.
- Ver inventario disponible.

### 👥 Usuario / Cliente

- Registrarse con datos personales.
- Iniciar sesión desde la tienda o página web.
- Buscar productos.
- Agregar artículos al carrito.
- Revisar productos antes de confirmar.
- Confirmar compra en la tienda física.

---

## 🔐 Seguridad

- Se implementa autenticación básica con validación de correo y contraseña (PasswordHash).
- Validación de roles para diferenciar entre usuarios **Cliente** y **Administrador**.

---

## 🔧 Estructura de Capas

### ✅ CapaDatos

- Conexión directa con SQL Server.
- Ejecuta procedimientos almacenados.
- Clases como `DConexionSql.cs`.

### ✅ CapaNegocio

- Reglas de validación.
- Métodos que se conectan a la capa de datos.
- Clases como `NConexionSql.cs`.

### ✅ CapaPresentacion

- Interfaz visual construida con Windows Forms.
- Formularios como `PLogin.cs`, `PMenuAdmin.cs`, `Pinicio.cs`.

### ✅ PasaYaAPI

- API RESTful con controladores para:
  - Autenticación (`AuthController`)
  - Gestión de carritos (`CarritoController`)
  - Productos (`ProductosController`)
- Contexto de base de datos: `PasaYaDbContext.cs`

---

## 🚀 Cómo Ejecutar el Proyecto

### 1. Clona el repositorio
```bash
git clone https://github.com/tu-usuario/PasaYa.git
```

### 2. Configura la base de datos
- Ejecuta el script SQL proporcionado en el archivo `database.sql` para crear la base de datos `PasaYa` en SQL Server.

### 3. Abre el proyecto en Visual Studio
- Abre el archivo `PasaYa.sln`.

### 4. Configura la cadena de conexión
- Asegúrate de modificar `App.config` y `appsettings.json` con los datos de tu servidor SQL Server.

### 5. Ejecuta primero la API y luego el cliente de escritorio

---

## 📌 Notas Finales

- Este sistema fue creado como un proyecto educativo y puede expandirse fácilmente para soportar más funcionalidades como métodos de pago en línea, facturación, historial de compras, etc.
- El diseño modular en capas permite mantener, escalar y testear el proyecto de forma eficiente.

---

## 🙋 Autor

**Josué Claros Roca**  
Estudiante de Ingeniería de Sistemas - Bolivia  
🔒 Apasionado por la tecnología, desarrollo de software.

---

## 📬 Contacto

- ✉️ Correo: [clarosrocajosue@gmail.com](mailto:clarosrocajosue@gmail.com)
- 💼 GitHub: [github.com/J0CIR0](https://github.com/J0CIR0)

---

## 📜 Licencia

Este proyecto se encuentra bajo la licencia **MIT**. Puedes usarlo, modificarlo y distribuirlo con fines educativos y personales.