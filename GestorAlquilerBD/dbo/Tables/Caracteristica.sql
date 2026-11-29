CREATE TABLE [dbo].[Caracteristica] (
    [IdCaracteristica] INT           IDENTITY (1, 1) NOT NULL,
    [Nombre]           VARCHAR (100) NOT NULL,
    [Unidad]           VARCHAR (30)  NULL,
    PRIMARY KEY CLUSTERED ([IdCaracteristica] ASC)
);

