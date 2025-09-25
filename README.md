# 🎲 Juguetería Mila — Proyecto Integrador (BD + API + APP)

## 📌 ¿Qué es Juguetería Mila?
**Juguetería Mila** es un sistema completo de gestión y catálogo de juguetes, desarrollado como **trabajo práctico integrador**.  
El proyecto está compuesto por tres capas principales que trabajan en conjunto:

1. **Base de Datos Relacional**  
   - Motor: **SQL Server 2014**  
   - Hosting: **Somee**  
   - Contiene las tablas `Usuarios` y `Juguetes`.  
   - Incluye datos iniciales (semilla) para pruebas y demostraciones.

2. **API RESTful**  
   - Tecnología: **ASP.NET Core Web API (.NET 8)**  
   - Hosting: **Somee**  
   - Expone endpoints CRUD para **Usuarios** y **Juguetes**.  
   - También sirve imágenes estáticas (usuarios y juguetes).  
   - Documentada con **Swagger** (`/swagger`).  

3. **Aplicación Móvil**  
   - Tecnología: **.NET MAUI Blazor Hybrid**  
   - Dispositivo de destino: **Android físico (APK Release)**  
   - Interfaz web moderna con **Bootstrap 5 + Blazor**.  
   - Consume la API alojada en Somee.  

---

## 🛠️ ¿Qué hace cada parte?

### 📂 Base de Datos
- **Usuarios**
  - Campos: `Id`, `Nombre`, `Email`, `Rol`, `Password`, `Imagen`.
  - Roles soportados:
    - **Administrador**: gestión total (usuarios + juguetes).
    - **General**: gestión parcial (solo juguetes).
    - **Invitado**: acceso al catálogo público.

- **Juguetes**
  - Campos: `Id`, `Nombre`, `Descripción`, `Precio`, `Stock`, `Categoría`, `Imagen`.
  - Permite CRUD completo y muestra imágenes servidas desde la API.

---

### 🌐 API (ASP.NET Core Web API)
- Endpoints RESTful:
  - `/api/usuarios` → ABM de usuarios.
  - `/api/juguetes` → ABM de juguetes.
- Sirve imágenes estáticas. 
 
---

### 📱 APP (MAUI Blazor Hybrid)
- Vistas principales:
  - **Login**: acceso según rol.
  - **Catálogo público**: listado de juguetes con imágenes.
  - **Gestión de Juguetes**: ABM según rol del usuario.
  - **Gestión de Usuarios**: disponible solo para rol **Administrador**.
- Autenticación básica implementada en la propia API.
- Se probó en:
  - **Windows Machine (Debug)**: usando API local.
  - **Android físico (Release)**: usando API en Somee.

---

## ⚙️ Requerimientos técnicos
- **Visual Studio 2022** (con workloads de ASP.NET y MAUI)
- **.NET 8 SDK**
- **SQL Server** (para desarrollo local)
- **Android SDK** (para compilar APK)

---

## 🔒 Seguridad
- Las credenciales de prueba **(usuarios y contraseñas)** han sido **bloqueadas(***) en la APP y en la API**.  
- La **cadena de conexión real** de Somee también fue **bloqueada(***).  
- En el repositorio público no se publican contraseñas ni datos sensibles.

---

## 👤 Autor
- **Jonatan Milanese**  
- 3º Año – ITES  
- 📧 yonyjmd@gmail.com  
- 📱 2954 629772  
- 📍 Toay – La Pampa  
- Materia: **Programación III - Móviles (TP4)**  

---

## 🚀 Resumen
En conjunto, **Juguetería Mila** demuestra cómo integrar:
- Una **base de datos relacional** (Somee),
- Una **API RESTful moderna** (ASP.NET Core),
- Una **aplicación móvil multiplataforma** (MAUI Blazor Hybrid),

Como construir un sistema completo de catálogo y gestión con roles, autenticación y operaciones CRUD reales.
