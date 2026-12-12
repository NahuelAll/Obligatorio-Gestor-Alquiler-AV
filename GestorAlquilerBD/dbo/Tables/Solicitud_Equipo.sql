CREATE TABLE [dbo].[Solicitud_Equipo] (
    [IdSolicitud]           INT              NOT NULL,
    [IdEquipo]              INT              NOT NULL,
    [CantidadRequerida]     INT              NOT NULL,
    PRIMARY KEY CLUSTERED ([IdSolicitud], [IdEquipo] ASC),
    CHECK       ([CantidadRequerida] > 0),
    FOREIGN KEY ([IdSolicitud]) REFERENCES [dbo].[Solicitud] ([IdSolicitud]),
    FOREIGN KEY ([IdEquipo]) REFERENCES [dbo].[Equipo] ([IdEquipo])
);

