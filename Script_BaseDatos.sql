CREATE DATABASE CentroSaludIbarra;
GO

USE CentroSaludIbarra;
GO

CREATE TABLE Usuarios (
    UsuarioId INT PRIMARY KEY IDENTITY(1,1),
    NombreUsuario VARCHAR(50) NOT NULL UNIQUE,
    Contrasenia VARCHAR(50) NOT NULL,
    Rol VARCHAR(20) NOT NULL
);

CREATE TABLE Pacientes (
    PacienteId INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(100) NOT NULL,
    Cedula VARCHAR(15) NOT NULL,
    Telefono VARCHAR(15)
);

CREATE TABLE Citas (
    CitaId INT PRIMARY KEY IDENTITY(1,1),
    PacienteId INT REFERENCES Pacientes(PacienteId),
    Fecha DATETIME NOT NULL,
    Motivo VARCHAR(200)
);
GO

-- Usuarios de prueba con distintos roles
INSERT INTO Usuarios (NombreUsuario, Contrasenia, Rol) VALUES
('admin', '1234', 'Admin'),
('operador1', '1234', 'Operador'),
('consulta1', '1234', 'Consulta');
GO

-- Pacientes de prueba
INSERT INTO Pacientes (Nombre, Cedula, Telefono) VALUES
('Juan Pérez', '1001234567', '0991234567'),
('María Lara', '1009876543', '0987654321');
GO

-- Citas de prueba
INSERT INTO Citas (PacienteId, Fecha, Motivo) VALUES
(1, '2026-07-02 09:00', 'Control general'),
(2, '2026-07-03 11:30', 'Consulta dental');
GO
