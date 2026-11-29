CREATE TABLE [dbo].[Preparacion] (
    [IdPreparacion] INT           IDENTITY (1, 1) NOT NULL,
    [Fecha]         DATE          NULL,
    [Responsable]   VARCHAR (100) NULL,
    [Observacion]   VARCHAR (250) NULL,
    PRIMARY KEY CLUSTERED ([IdPreparacion] ASC)
);

