CREATE TABLE [dbo].[Traslado] (
    [IdTraslado]     INT           IDENTITY (1, 1) NOT NULL,
    [FechaDesde]     DATE          DEFAULT (getdate()) NOT NULL,
    [FechaHasta]     DATE          NULL,
    [Motivo]         VARCHAR (100) NULL,
    [Id_DepoOrigen]  INT           NOT NULL,
    [Id_DepoDestino] INT           NOT NULL,
    PRIMARY KEY CLUSTERED ([IdTraslado] ASC),
    FOREIGN KEY ([Id_DepoDestino]) REFERENCES [dbo].[Deposito] ([IdDeposito]),
    FOREIGN KEY ([Id_DepoOrigen]) REFERENCES [dbo].[Deposito] ([IdDeposito])
);

