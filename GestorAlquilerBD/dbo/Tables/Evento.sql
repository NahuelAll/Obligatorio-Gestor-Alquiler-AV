CREATE TABLE [dbo].[Evento] (
    [IdEvento]            INT           IDENTITY (1, 1) NOT NULL,
    [NombEvento]          VARCHAR (80)  NOT NULL,
    [TipoEvento]          VARCHAR (3)   NOT NULL,
    [FechaInicio]         DATE          NOT NULL,
    [FechaFin]            DATE          NOT NULL,
    [Direccion]           VARCHAR (150) NOT NULL,
    [HoraInicio]          TIME (7)      NOT NULL,
    [HoraFin]             TIME (7)      NOT NULL,
    [CantidadAsistencias] INT           NOT NULL,
    PRIMARY KEY CLUSTERED ([IdEvento] ASC),
    CHECK ([FechaFin] > [FechaInicio] OR ([FechaFin] = [FechaInicio] AND [HoraFin] > [HoraInicio])),
    CHECK ([CantidadAsistencias]>=(0)),
    -- casamientos = CAS | congresos = CON | fiestas = FIE | espectaculos = ESP | presentacion empresariales = PRE | actividad institucional = ACT |
    CHECK ([TipoEvento]='ACT' OR [TipoEvento]='PRE' OR [TipoEvento]='ESP' OR [TipoEvento]='FIE' OR [TipoEvento]='CON' OR [TipoEvento]='CAS')
);

