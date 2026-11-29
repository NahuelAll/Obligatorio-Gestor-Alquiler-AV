CREATE TABLE [dbo].[Tecnico_Evento] (
    [IdTecnico]  INT      NOT NULL,
    [IdEvento]   INT      NOT NULL,
    [FechaDesde] DATE     NULL,
    [FechaHasta] DATE     NULL,
    [HoraDesde]  TIME (7) NULL,
    [HoraHasta]  TIME (7) NULL,
    PRIMARY KEY CLUSTERED ([IdTecnico] ASC, [IdEvento] ASC),
    FOREIGN KEY ([IdEvento]) REFERENCES [dbo].[Evento] ([IdEvento]),
    FOREIGN KEY ([IdTecnico]) REFERENCES [dbo].[Tecnico] ([IdTecnico])
);

