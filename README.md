# Sistema de Inspecciones

## Descripción

Sistema de gestión de inspecciones desarrollado para facilitar la administración, seguimiento y registro de inspecciones, centralizando la información y permitiendo una gestión más organizada de los procesos.

El proyecto busca digitalizar y simplificar las tareas relacionadas con las inspecciones y sus relacionados, facilitando el acceso a la información y la organización de los datos.

## Funcionalidades

- Gestión de obras a cargo de la empresa (propias y tercerizados)
- Gestión y seguimiento de empleados (propios y tercerizados).
- Gestión de inspecciones, requisitos y conformidades de obras.
- Registro y consulta de información.
- Administración de datos mediante una base de datos.

## Tecnologías utilizadas

- C#
- .NET
- ASP.NET Core / Blazor
- Entity Framework Core
- SQL Server

## Arquitectura

El sistema utiliza una arquitectura en capas (Layered Architecture), organizando sus componentes en diferentes responsabilidades para facilitar el mantenimiento, la reutilización y la organización del código.

- **Presentación:** interfaz de usuario y comunicación con el sistema.
- **Controllers:** recepción y gestión de solicitudes, coordinando las operaciones correspondientes.
- **Repositorios:** encapsulan las operaciones de acceso y gestión de datos, junto con la lógica implementada en esta capa.
- **Entidades:** representan los objetos y estructuras de datos del dominio.
- **Base de datos:** persistencia de la información del sistema.

Esta separación permite organizar el código, reducir el acoplamiento entre componentes y facilitar futuras modificaciones y ampliaciones del sistema.

## Autor

Desarrollado por Mariano Hernández.

Proyecto realizado como práctica de desarrollo de software.
