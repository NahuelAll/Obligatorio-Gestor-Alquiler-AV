CREATE TABLE [dbo].[TipoEquipo_Contratacion] (
    [IdContrat]       INT             NOT NULL,
    [IdTipo_Equip]    INT             NOT NULL,
    [Cantidad]        INT             NOT NULL,
    [DiasContratados] INT             NOT NULL,
    [PrecioUnitario]  DECIMAL (12, 2) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdContrat] ASC, [IdTipo_Equip] ASC),
    CHECK ([Cantidad]>(0)),
    CHECK ([DiasContratados]>(0)),
    CHECK ([PrecioUnitario]>=(0)),
    FOREIGN KEY ([IdContrat]) REFERENCES [dbo].[Contratacion] ([IdContrat]),
    FOREIGN KEY ([IdTipo_Equip]) REFERENCES [dbo].[Tipo_Equipo] ([IdTipo_Equip])
);

