CREATE TABLE [dbo].[CargoAdicional]
(
	IdCargo INT IDENTITY(1,1) PRIMARY KEY,
    Descripcion VARCHAR(200) NOT NULL,
    Monto DECIMAL(12,2) NOT NULL,

    IdDetalleDevolucion INT NOT NULL,

    CHECK (Monto > 0),

    FOREIGN KEY (IdDetalleDevolucion)
        REFERENCES Devolucion_Equipo(IdDetalleDevolucion)
)
