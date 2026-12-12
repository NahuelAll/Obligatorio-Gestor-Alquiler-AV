CREATE TABLE [dbo].[Existencia] (
    [IdExistencia]  INT IDENTITY (1, 1) NOT NULL,
    [CantidadTotal] INT NOT NULL,
    [IdEquipo]      INT NULL,
    [IdDeposito]    INT NULL,
    PRIMARY KEY CLUSTERED ([IdExistencia] ASC),
    CHECK ([CantidadTotal]>=(0)),
    FOREIGN KEY ([IdDeposito]) REFERENCES [dbo].[Deposito] ([IdDeposito]),
    FOREIGN KEY ([IdEquipo]) REFERENCES [dbo].[Equipo] ([IdEquipo]),
    UNIQUE NONCLUSTERED ([IdDeposito] ASC),
    UNIQUE NONCLUSTERED ([IdEquipo] ASC)
);

