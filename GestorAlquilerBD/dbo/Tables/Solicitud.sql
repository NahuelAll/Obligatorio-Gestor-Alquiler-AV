CREATE TABLE [dbo].[Solicitud] (
    [IdSolicitud] INT              IDENTITY (1, 1) NOT NULL,
    [Fecha]       DATE             DEFAULT (getdate()) NOT NULL,
    [Estado]      VARCHAR (30)     NOT NULL,
    [IdCli]       UNIQUEIDENTIFIER NOT NULL,
    [IdEvento]    INT              NOT NULL,
    PRIMARY KEY CLUSTERED ([IdSolicitud] ASC),
    FOREIGN KEY ([IdCli]) REFERENCES [dbo].[Cliente] ([IdCli]),
    FOREIGN KEY ([IdEvento]) REFERENCES [dbo].[Evento] ([IdEvento])
);

