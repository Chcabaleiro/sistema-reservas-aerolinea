\#Sistema de Reservas de Aerolínea



\#Descripción

Prototipo de sistema para la gestión de reservas de vuelos. Permite administrar rutas, aeronaves, vuelos y usuarios, aplicando reglas de negocio propias del dominio aeronáutico.



\#Objetivo

Simular el funcionamiento de un sistema real de venta de pasajes, contemplando validaciones como alcance de aeronaves, frecuencia de vuelos y estructura de rutas.



\#Tecnologías utilizadas

\- C#

\- .NET

\- Programación Orientada a Objetos



\#Arquitectura

El sistema está organizado en capas:

\- \*\*Dominio\*\*: entidades y lógica de negocio

\- \*\*Consola\*\*: interacción con el usuario



\#Funcionalidades principales

\- Gestión de aeronaves (fabricante, modelo, alcance, costos)

\- Definición de rutas entre aeropuertos

\- Creación de vuelos con validación de alcance

\- Manejo de frecuencias semanales

\- Validación de reglas de negocio



\#Reglas de negocio destacadas

\- El avión debe tener alcance suficiente para cubrir la ruta

\- Formato válido de número de vuelo (2 letras + 1-4 números)

\- Identificación única de aeropuertos mediante código IATA



\#Ejecución

1\. Clonar el repositorio

2\. Abrir el archivo `.sln` en Visual Studio

3\. Ejecutar el proyecto desde la capa Consola



\#Autor

\- Christian Cabaleiro.

