CREATE TABLE [dbo].[Contratacion] (
    [IdContrat]    INT             IDENTITY (1, 1) NOT NULL,
    [Fecha]        DATE            DEFAULT (getdate()) NOT NULL,
    [FechaDesde]   DATE            NOT NULL,
    [FechaHasta]   DATE            NOT NULL,
    [Estado]       CHAR (1)        NOT NULL,
    [ImporteTotal] DECIMAL (12, 2) NOT NULL,
    [Observacion]  VARCHAR (200)   NULL,
    [IdSolicitud]  INT             NOT NULL,
    PRIMARY KEY CLUSTERED ([IdContrat] ASC),
    -- A = aceptada, M = modificada, R = rechazada, F = Finalizada.
    CHECK ([Estado]='F' OR [Estado]='R' OR [Estado]='M' OR [Estado]='A'),
    CHECK ([FechaHasta] >= [FechaDesde]),
    FOREIGN KEY ([IdSolicitud]) REFERENCES [dbo].[Solicitud] ([IdSolicitud]),
    UNIQUE NONCLUSTERED ([IdSolicitud] ASC)
);

