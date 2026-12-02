CREATE TABLE [dbo].[Tarifa] (
    [IDTarifa]      INT             IDENTITY (1, 1) NOT NULL,
    [Precio]        DECIMAL (12, 2) NOT NULL,
    [VigenciaDesde] DATE            NOT NULL,
    [VigenciaHasta] DATE            NOT NULL,
    [DiasMin]       INT             NULL DEFAULT 1,
    [DiasMax]       INT             NULL,
    [IdTipo_Equip]  INT             NULL,
    PRIMARY KEY CLUSTERED ([IDTarifa] ASC),
    CHECK ([DiasMin] >= 0),
    CHECK ([DiasMax] > [DiasMin]),
    FOREIGN KEY ([IdTipo_Equip]) REFERENCES [dbo].[Tipo_Equipo] ([IdTipo_Equip])
);

