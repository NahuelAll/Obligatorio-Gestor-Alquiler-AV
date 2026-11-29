CREATE TABLE [dbo].[Equipo_Devolucion] (
    [IdDevolucion] INT           NOT NULL,
    [IdEquipo]     INT           NOT NULL,
    [Estado]       VARCHAR (50)  NULL,
    [Observacion]  VARCHAR (250) NULL,
    PRIMARY KEY CLUSTERED ([IdDevolucion] ASC, [IdEquipo] ASC),
    FOREIGN KEY ([IdDevolucion]) REFERENCES [dbo].[Devolucion] ([IdDevolucion]),
    FOREIGN KEY ([IdEquipo]) REFERENCES [dbo].[Equipo] ([IdEquipo])
);

