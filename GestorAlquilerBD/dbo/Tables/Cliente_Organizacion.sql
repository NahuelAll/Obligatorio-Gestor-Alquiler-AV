CREATE TABLE [dbo].[Cliente_Organizacion] (
    [IdCli_O]            UNIQUEIDENTIFIER NOT NULL,
    [RUT]                VARCHAR(8)              NOT NULL,
    [NombreOrganizacion] VARCHAR (60)     NOT NULL,
    [Proposito]          VARCHAR (200)    NULL,
    PRIMARY KEY CLUSTERED ([IdCli_O] ASC),
    FOREIGN KEY ([IdCli_O]) REFERENCES [dbo].[Cliente] ([IdCli]),
    UNIQUE NONCLUSTERED ([RUT] ASC)
);

