CREATE TABLE [dbo].[Pago] (
    [IdPago]    INT             IDENTITY (1, 1)     NOT NULL,
    [Fecha]     DATE            DEFAULT (getdate()) NOT NULL,
    [Monto]     DECIMAL (12, 2) NOT NULL,
    [MedioPago] CHAR (1)        NOT NULL,
    [IdContrat] INT             NOT NULL,
    PRIMARY KEY CLUSTERED ([IdPago] ASC),
    CHECK ([MedioPago]='E' OR [MedioPago]='T'),
    CHECK ([Monto]>(0)),
    FOREIGN KEY ([IdContrat]) REFERENCES [dbo].[Contratacion] ([IdContrat])
);

