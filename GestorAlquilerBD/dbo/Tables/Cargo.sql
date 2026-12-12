CREATE TABLE [dbo].[Cargo]
(
	[IdCargo]   INT                 IDENTITY(1,1)   NOT NULL,
    [Monto]     DECIMAL(12, 2)      NOT NULL,
    [Motivo]    VARCHAR(200)        NOT NULL,
    [IdContrat] INT                 NOT NULL,
    [IdDetalleDevolucion]  INT             NOT NULL
    PRIMARY KEY CLUSTERED ([IdCargo] ASC),
    CHECK ([Monto] > 0),
    FOREIGN KEY ([IdContrat]) REFERENCES [dbo].[Contratacion] ([IdContrat]),
    FOREIGN KEY ([IdDetalleDevolucion]) REFERENCES [dbo].[Devolucion_Equipo] ([IdDetalleDevolucion])
)
