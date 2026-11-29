CREATE TABLE [dbo].[Compra] (
    [IdCompra]   INT             IDENTITY (1, 1) NOT NULL,
    [Fecha]      DATE            DEFAULT (getdate()) NOT NULL,
    [Total]      DECIMAL (12, 2) NOT NULL,
    [IdProvedor] INT             NULL,
    PRIMARY KEY CLUSTERED ([IdCompra] ASC),
    CHECK ([Total]>=(0)),
    FOREIGN KEY ([IdProvedor]) REFERENCES [dbo].[Proveedor] ([IdProvedor])
);

