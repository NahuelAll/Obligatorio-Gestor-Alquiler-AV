CREATE TABLE [dbo].[Tel_Tecnico] (
    [IdTecnico] INT          NOT NULL,
    [TelTec]    VARCHAR (20) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdTecnico] ASC, [TelTec] ASC),
    FOREIGN KEY ([IdTecnico]) REFERENCES [dbo].[Tecnico] ([IdTecnico]),
    UNIQUE NONCLUSTERED ([TelTec] ASC)
);

