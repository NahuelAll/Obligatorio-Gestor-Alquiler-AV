CREATE TABLE [dbo].[Equipo_Caracteristica] (
    [IdEquipo]         INT           NOT NULL,
    [IdCaracteristica] INT           NOT NULL,
    [Valor]            VARCHAR (100) NULL,
    PRIMARY KEY CLUSTERED ([IdEquipo] ASC, [IdCaracteristica] ASC),
    FOREIGN KEY ([IdCaracteristica]) REFERENCES [dbo].[Caracteristica] ([IdCaracteristica]),
    FOREIGN KEY ([IdEquipo]) REFERENCES [dbo].[Equipo] ([IdEquipo])
);

