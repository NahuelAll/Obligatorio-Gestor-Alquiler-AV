CREATE TABLE [dbo].[Solicitud_TipoEquipo] (
    [IdSolicitud]       INT NOT NULL,
    [IdTipo_Equip]      INT NOT NULL,
    [CantidadRequerida] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IdSolicitud] ASC, [IdTipo_Equip] ASC),
    FOREIGN KEY ([IdSolicitud]) REFERENCES [dbo].[Solicitud] ([IdSolicitud]),
    FOREIGN KEY ([IdTipo_Equip]) REFERENCES [dbo].[Tipo_Equipo] ([IdTipo_Equip])
);

