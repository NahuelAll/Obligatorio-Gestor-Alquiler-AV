CREATE TABLE [dbo].[Cliente_Particular] (
    [IdCli_P]     UNIQUEIDENTIFIER NOT NULL,
    [CI]          VARCHAR (8)      NOT NULL,
    [NombreCli]   VARCHAR (50)     NOT NULL,
    [ApellidoCli] VARCHAR (50)     NOT NULL,
    PRIMARY KEY CLUSTERED ([IdCli_P] ASC),
    FOREIGN KEY ([IdCli_P]) REFERENCES [dbo].[Cliente] ([IdCli])
);

