CREATE TABLE [dbo].[Mantenimiento] (
    [IdMantenimiento]   INT             IDENTITY (1, 1) NOT NULL,
    [Fecha]             DATE            NOT NULL,
    [TipoMantenimiento] VARCHAR (60)    NULL,
    [Motivo]            VARCHAR (250)   NULL,
    [Resultado]         VARCHAR (250)   NULL,
    [Costo]             DECIMAL (12, 2) NOT NULL,
    [IdEquipo]          INT             NOT NULL,
    PRIMARY KEY CLUSTERED ([IdMantenimiento] ASC),
    FOREIGN KEY ([IdEquipo]) REFERENCES [dbo].[Equipo] ([IdEquipo])
);

