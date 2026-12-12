CREATE TABLE [dbo].[Preparacion] (
    [IdPreparacion] INT           IDENTITY (1, 1) NOT NULL,
    [IdContrat]     INT           NOT NULL,
    [Fecha]         DATE          NOT NULL DEFAULT(GETDATE()),
    [Responsable]   VARCHAR (100) NULL,
    [Observacion]   VARCHAR (250) NULL,
    PRIMARY KEY CLUSTERED ([IdPreparacion] ASC),
    FOREIGN KEY ([IdContrat]) REFERENCES [dbo].[Contratacion] ([IdContrat]),
    UNIQUE NONCLUSTERED ([IdContrat] ASC)
);

