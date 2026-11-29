CREATE TABLE [dbo].[Cliente_Empresa] (
    [IdCli_E]     UNIQUEIDENTIFIER NOT NULL,
    [RUT]         VARCHAR (12)     NOT NULL,
    [RazonSocial] VARCHAR (60)     NOT NULL,
    PRIMARY KEY CLUSTERED ([IdCli_E] ASC),
    FOREIGN KEY ([IdCli_E]) REFERENCES [dbo].[Cliente] ([IdCli]),
    UNIQUE NONCLUSTERED ([RUT] ASC)
);

