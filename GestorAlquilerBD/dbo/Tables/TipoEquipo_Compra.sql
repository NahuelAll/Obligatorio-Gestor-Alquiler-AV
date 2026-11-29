CREATE TABLE [dbo].[TipoEquipo_Compra] (
    [IdCompra]      INT             NOT NULL,
    [IdTipo_Equip]  INT             NOT NULL,
    [Cantidad]      INT             NOT NULL,
    [CostoUnitario] DECIMAL (12, 2) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdCompra] ASC, [IdTipo_Equip] ASC),
    CHECK ([Cantidad]>(0)),
    CHECK ([CostoUnitario]>=(0)),
    FOREIGN KEY ([IdCompra]) REFERENCES [dbo].[Compra] ([IdCompra]),
    FOREIGN KEY ([IdTipo_Equip]) REFERENCES [dbo].[Tipo_Equipo] ([IdTipo_Equip])
);

