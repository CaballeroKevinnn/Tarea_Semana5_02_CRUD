
USE cuarto25m26;

CREATE TABLE Roles (
    Id_Rol INT IDENTITY(1,1) PRIMARY KEY,
    Nombre_Rol NVARCHAR(50) NOT NULL,
    Descripcion NVARCHAR(200) NULL,
    Estado BIT NOT NULL DEFAULT 1,
    Fecha_Creacion DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Roles_Nombre UNIQUE (Nombre_Rol)
);

CREATE TABLE Usuarios (
    Id_Usuario INT IDENTITY(1,1) PRIMARY KEY,
    Nombre_Usuario NVARCHAR(100) NOT NULL,
    Apellido_Usuario NVARCHAR(100) NOT NULL,
    Cedula_Usuario NVARCHAR(20) NOT NULL,
    Fecha_Ingreso DATETIME NOT NULL DEFAULT GETDATE(),
    Estado BIT NOT NULL DEFAULT 1,
    contasenia NVARCHAR(100) NOT NULL,
    Correo_Usuario NVARCHAR(100) NOT NULL,
    Id_Rol INT NULL,
    CONSTRAINT UQ_Usuarios_Correo UNIQUE (Correo_Usuario),
    CONSTRAINT UQ_Usuarios_Cedula UNIQUE (Cedula_Usuario),
    CONSTRAINT FK_Usuarios_Roles FOREIGN KEY (Id_Rol) REFERENCES Roles(Id_Rol) ON DELETE SET NULL
);


CREATE TABLE Clientes (
    id INT IDENTITY(1,1) PRIMARY KEY,
    Nombres NVARCHAR(100) NOT NULL,
    Apellidos NVARCHAR(100) NOT NULL,
    Direcion NVARCHAR(200) NULL,
    RUC NVARCHAR(20) NULL,
    Telefono NVARCHAR(20) NULL,
    Correo NVARCHAR(100) NULL,
    Estado BIT NOT NULL DEFAULT 1
);

INSERT INTO Roles (Nombre_Rol, Descripcion, Estado)
VALUES 
    ('Administrador', 'Control total del sistema', 1),
    ('Usuario', 'Usuario estandar', 1),
    ('Supervisor', 'Supervisa operaciones', 1),
    ('Invitado', 'Solo lectura', 1);

INSERT INTO Usuarios (Nombre_Usuario, Apellido_Usuario, Cedula_Usuario, Estado, contasenia, Correo_Usuario, Id_Rol)
VALUES 
    ('Juan', 'Perez', '1234567890', 1, '123456', 'admin@sistema.com', 1),
    ('Maria', 'Garcia', '0987654321', 1, '123456', 'maria@sistema.com', 2),
    ('Carlos', 'Lopez', '1122334455', 1, '123456', 'carlos@sistema.com', 3);

SELECT 'Roles creados:' AS Mensaje, COUNT(*) AS Total FROM Roles;
SELECT 'Usuarios creados:' AS Mensaje, COUNT(*) AS Total FROM Usuarios;

SELECT * FROM Roles;
SELECT * FROM Usuarios;