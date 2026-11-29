CREATE TABLE [dbo].[Evento] (
    [IdEvento]            INT           IDENTITY (1, 1) NOT NULL,
    [NombEvento]          VARCHAR (80)  NULL,
    [TipoEvento]          VARCHAR (3)   NOT NULL,
    [FechaInicio]         DATE          DEFAULT (getdate()) NOT NULL,
    [FechaFin]            DATE          NOT NULL,
    [Direccion]           VARCHAR (150) NOT NULL,
    [HoraInicio]          TIME (7)      NOT NULL,
    [HoraFin]             TIME (7)      NOT NULL,
    [CantidadAsistencias] INT           NOT NULL,
    PRIMARY KEY CLUSTERED ([IdEvento] ASC),
    CHECK ([CantidadAsistencias]>=(0)),
    CHECK ([TipoEvento]='ACT' OR [TipoEvento]='PRE' OR [TipoEvento]='ESP' OR [TipoEvento]='FIE' OR [TipoEvento]='CON' OR [TipoEvento]='CAS')
);

