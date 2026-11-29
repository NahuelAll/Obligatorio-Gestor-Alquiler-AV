CREATE TABLE [dbo].[Detalle_Devolucion] (
    [IdDevolucion] INT           NOT NULL,
    [IdTipo_Equip] INT           NOT NULL,
    [Cantidad]     INT           NOT NULL,
    [Estado]       VARCHAR (50)  NULL,
    [Observacion]  VARCHAR (250) NULL,
    PRIMARY KEY CLUSTERED ([IdDevolucion] ASC, [IdTipo_Equip] ASC),
    CHECK ([Cantidad]>(0)),
    FOREIGN KEY ([IdDevolucion]) REFERENCES [dbo].[Devolucion] ([IdDevolucion]),
    FOREIGN KEY ([IdTipo_Equip]) REFERENCES [dbo].[Tipo_Equipo] ([IdTipo_Equip])
);

