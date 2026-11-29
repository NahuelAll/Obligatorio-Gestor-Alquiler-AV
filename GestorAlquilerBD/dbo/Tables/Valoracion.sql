CREATE TABLE [dbo].[Valoracion] (
    [IdValoracion]       INT              IDENTITY (1, 1) NOT NULL,
    [ObjetivoValoracion] VARCHAR (150)    NULL,
    [Fecha]              DATE             NULL,
    [Puntuacion]         INT              NOT NULL,
    [Comentario]         VARCHAR (250)    NULL,
    [IdContrat]          INT              NOT NULL,
    [IdCli]              UNIQUEIDENTIFIER NOT NULL,
    PRIMARY KEY CLUSTERED ([IdValoracion] ASC),
    CHECK ([Puntuacion]>=(0) AND [Puntuacion]<=(100)),
    FOREIGN KEY ([IdCli]) REFERENCES [dbo].[Cliente] ([IdCli]),
    FOREIGN KEY ([IdContrat]) REFERENCES [dbo].[Contratacion] ([IdContrat])
);

