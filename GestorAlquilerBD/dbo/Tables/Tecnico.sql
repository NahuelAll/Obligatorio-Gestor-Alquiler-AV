CREATE TABLE [dbo].[Tecnico] (
    [IdTecnico]   INT           IDENTITY (1, 1) NOT NULL,
    [NombreTec]   VARCHAR (80)  NOT NULL,
    [ApellidoTec] VARCHAR (80)  NOT NULL,
    [EmailTec]    VARCHAR (100) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdTecnico] ASC),
    UNIQUE NONCLUSTERED ([EmailTec] ASC)
);

