CREATE TABLE [dbo].[Devolucion_TipoEquipo] (
    [IdTipo_Equip] INT           NOT NULL,
    [IdDevolucion] INT           NOT NULL,
    [Cantidad]     SMALLINT      NOT NULL,
    [Estado]       VARCHAR (3)   NULL,
    [Observacion]  VARCHAR (250) NULL,
    PRIMARY KEY CLUSTERED ([IdTipo_Equip] ASC, [IdDevolucion] ASC),
    CHECK ([Estado]='MAN' OR [Estado]='FAL' OR [Estado]='DAN' OR [Estado]='OK'),
    FOREIGN KEY ([IdDevolucion]) REFERENCES [dbo].[Devolucion] ([IdDevolucion]),
    FOREIGN KEY ([IdTipo_Equip]) REFERENCES [dbo].[Tipo_Equipo] ([IdTipo_Equip])
);

