CREATE TABLE Restaurante (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Especialidad NVARCHAR(100),
    HorarioApertura TIME,
    HorarioCierre TIME
);

CREATE TABLE Pedido (
    IdPedido INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT,
    FechaHora DATETIME,
    CostoEnvio DECIMAL(18, 2) CONSTRAINT CHK_CostoEnvio CHECK (CostoEnvio >= 0)
);

CREATE TABLE DetallePedido (
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    IdPedido INT,
    IdPlatillo INT,
    Cantidad INT CONSTRAINT CHK_Cantidad CHECK (Cantidad > 0),
    Subtotal DECIMAL(18, 2),
    CONSTRAINT FK_DetallePedido_Pedido FOREIGN KEY (IdPedido) REFERENCES Pedido(IdPedido)
);
