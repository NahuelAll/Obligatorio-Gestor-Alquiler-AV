CREATE TABLE [dbo].[Devolucion_Equipo] (
    [IdEquipo]     INT           NOT NULL,
    IdDetalleDevolucion INT IDENTITY(1,1) PRIMARY KEY,
    [IdDevolucion] INT           NOT NULL,
    [Cantidad]     SMALLINT      NOT NULL,
    [Estado]       VARCHAR (3)   NULL,
    [Observacion]  VARCHAR (250) NULL,
    PRIMARY KEY CLUSTERED ([IdEquipo] ASC, [IdDevolucion] ASC),
    CHECK ([Estado]='MAN' OR [Estado]='FAL' OR [Estado]='DAN' OR [Estado]='OK'),
    FOREIGN KEY ([IdDevolucion]) REFERENCES [dbo].[Devolucion] ([IdDevolucion]),
    FOREIGN KEY ([IdEquipo]) REFERENCES [dbo].[Equipo] ([IdEquipo])
);

