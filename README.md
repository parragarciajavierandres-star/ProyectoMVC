# ProyectoMVC

Proyecto desarrollado en ASP.NET Core MVC como práctica de la arquitectura Modelo - Vista - Controlador (MVC).

## 📌 Descripción

El sistema permite registrar y visualizar información de:

- Clientes
- Técnicos
- Electrodomésticos
- Reparaciones

La información es capturada mediante formularios, enviada a través de controladores y posteriormente mostrada en una vista de resultados.

---

## 🛠 Tecnologías Utilizadas

- ASP.NET Core MVC
- C#
- Razor Views (.cshtml)
- HTML5
- Bootstrap
- Visual Studio 2022

---

## 📂 Estructura del Proyecto

```plaintext
ProyectoMVC
│
├── Controllers
│   ├── ClienteController.cs
│   ├── TecnicoController.cs
│   ├── ElectrodomesticoController.cs
│   └── ReparacionController.cs
│
├── Models
│   ├── Cliente.cs
│   ├── Tecnico.cs
│   ├── Electrodomestico.cs
│   └── Reparacion.cs
│
├── Views
│   ├── Cliente
│   ├── Tecnico
│   ├── Electrodomestico
│   └── Reparacion
│
└── Program.cs
```

---

## 🏗 Arquitectura MVC

### Modelo (Model)

Contiene las clases que representan la información del sistema:

- Cliente
- Tecnico
- Electrodomestico
- Reparacion

### Vista (View)

Contiene los formularios y las páginas donde se muestran los datos capturados.

### Controlador (Controller)

Recibe la información enviada desde los formularios y la envía a las vistas correspondientes.

---

## 📋 Funcionalidades Implementadas

### Cliente

- Captura nombre
- Captura apellidos
- Captura DNI
- Captura dirección
- Captura teléfono
- Muestra la información capturada

### Técnico

- Captura nombre
- Captura apellidos
- Captura NIF
- Captura móvil
- Muestra la información capturada

### Electrodoméstico

- Captura tipo
- Captura modelo
- Captura precio
- Muestra la información capturada

### Reparación

- Captura descripción
- Captura fecha
- Captura hora
- Captura coste
- Captura garantía
- Muestra la información capturada

---

## 🔄 Flujo de Funcionamiento

```plaintext
Formulario
      ↓
Controlador
      ↓
Modelo
      ↓
Vista Resultado
```

1. El usuario diligencia un formulario.
2. La información es enviada mediante POST al controlador.
3. El controlador recibe los datos.
4. Los datos son enviados a una vista de resultado.
5. La vista muestra la información capturada.

---

## ▶️ Ejecución

1. Abrir el proyecto en Visual Studio 2022.
2. Ejecutar mediante HTTPS o IIS Express.
3. Navegar a cualquiera de las siguientes rutas:

```plaintext
/Cliente
/Tecnico
/Electrodomestico
/Reparacion
```

---

## 👨‍💻 Autor

Javier Parra

Estudiante de Ingeniería de Sistemas  
Universidad Autónoma del Caribe

---

## 📚 Proyecto Académico

Taller práctico de ASP.NET Core MVC enfocado en la implementación de formularios, controladores, vistas y paso de parámetros entre componentes de la arquitectura MVC.
