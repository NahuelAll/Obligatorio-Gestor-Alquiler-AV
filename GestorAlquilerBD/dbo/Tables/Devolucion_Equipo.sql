CREATE TABLE [dbo].[Devolucion_Equipo] (
    [IdDetalleDevolucion] INT           IDENTITY (1, 1) NOT NULL,
    [IdEquipo]            INT           NOT NULL,
    [IdDevolucion]        INT           NOT NULL,
    [Cantidad]            SMALLINT      NOT NULL,
    [Estado]              VARCHAR (3)   NOT NULL,
    [Observacion]         VARCHAR (250) NULL,
    PRIMARY KEY CLUSTERED ([IdDetalleDevolucion] ASC),
    UNIQUE NONCLUSTERED ([IdEquipo] ASC, [IdDevolucion] ASC, [Estado] ASC),
    CHECK ([Cantidad] > 0),
    CHECK ([Estado]='MAN' OR [Estado]='FAL' OR [Estado]='DAN' OR [Estado]='OK'),
    FOREIGN KEY ([IdDevolucion]) REFERENCES [dbo].[Devolucion] ([IdDevolucion]),
    FOREIGN KEY ([IdEquipo]) REFERENCES [dbo].[Equipo] ([IdEquipo])
);