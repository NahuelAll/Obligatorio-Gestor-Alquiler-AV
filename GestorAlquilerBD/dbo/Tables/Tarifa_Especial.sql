CREATE TABLE [dbo].[Tarifa_Especial] (
    [IDTarifa]    INT          NOT NULL,
    [TipoCliente] VARCHAR (50) NULL,
    [TipoEvento]  VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([IDTarifa] ASC),
    FOREIGN KEY ([IDTarifa]) REFERENCES [dbo].[Tarifa] ([IDTarifa])
);

