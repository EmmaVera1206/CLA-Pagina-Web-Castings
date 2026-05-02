# CLA Casting Web

Sistema web para la gestión de castings del programa "Cuando los Ángeles Caen".

## Objetivo

Desarrollar una plataforma web oficial donde los talentos interesados puedan registrarse, completar su perfil, consultar castings disponibles y postularse. El administrador puede gestionar castings, revisar perfiles, aceptar o rechazar postulaciones y consultar mensajes de contacto.

## Tecnologías utilizadas

- ASP.NET Core MVC
- ASP.NET Core Identity
- Entity Framework Core
- SQL Server LocalDB
- Bootstrap
- C#
- HTML, CSS y JavaScript

## Roles

### Administrador
- Crear, editar y eliminar castings.
- Publicar o despublicar convocatorias.
- Ver actores registrados.
- Activar o desactivar actores.
- Revisar postulaciones.
- Aceptar o rechazar postulaciones.
- Ver mensajes de contacto.

### Actor
- Crear cuenta.
- Completar perfil.
- Subir fotografías y CV.
- Consultar castings.
- Postularse.
- Revisar estado de sus postulaciones.

## Usuarios de prueba

Administrador:
Correo: admin@cla.com
Contraseña: Admin123!

Actor:
Correo: actor@cla.com
Contraseña: Actor123!

## Cómo ejecutar

1. Abrir la solución en Visual Studio.
2. Revisar la cadena de conexión en appsettings.json.
3. Abrir Package Manager Console.
4. Ejecutar:

Update-Database

5. Ejecutar el proyecto con Ctrl + F5.
