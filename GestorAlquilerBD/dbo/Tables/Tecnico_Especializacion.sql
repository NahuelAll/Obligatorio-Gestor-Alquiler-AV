CREATE TABLE [dbo].[Tecnico_Especializacion] (
    [IdTecnico]         INT NOT NULL,
    [IdEspecializacion] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IdTecnico] ASC, [IdEspecializacion] ASC),
    FOREIGN KEY ([IdEspecializacion]) REFERENCES [dbo].[Especializacion] ([IdEspecializacion]),
    FOREIGN KEY ([IdTecnico]) REFERENCES [dbo].[Tecnico] ([IdTecnico])
);

