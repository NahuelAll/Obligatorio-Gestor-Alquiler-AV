CREATE TABLE [dbo].[Proveedor] (
    [IdProvedor] INT           IDENTITY (1, 1) NOT NULL,
    [NombreProv] VARCHAR (80)  NULL,
    [EmailProv]  VARCHAR (100) NOT NULL,
    [TelProv]    VARCHAR (20)  NOT NULL,
    PRIMARY KEY CLUSTERED ([IdProvedor] ASC),
    UNIQUE NONCLUSTERED ([EmailProv] ASC),
    UNIQUE NONCLUSTERED ([TelProv] ASC)
);

