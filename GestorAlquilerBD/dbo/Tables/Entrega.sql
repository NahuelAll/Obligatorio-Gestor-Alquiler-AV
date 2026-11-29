CREATE TABLE [dbo].[Entrega] (
    [IdEntrega]   INT           IDENTITY (1, 1) NOT NULL,
    [Fecha]       DATE          NULL,
    [TipoEntrega] CHAR (1)      NOT NULL,
    [Responsable] VARCHAR (100) NULL,
    [IdContrat]   INT           NOT NULL,
    PRIMARY KEY CLUSTERED ([IdEntrega] ASC),
    CHECK ([TipoEntrega]='S' OR [TipoEntrega]='E' OR [TipoEntrega]='D'),
    FOREIGN KEY ([IdContrat]) REFERENCES [dbo].[Contratacion] ([IdContrat]),
    UNIQUE NONCLUSTERED ([IdContrat] ASC)
);

