CREATE TABLE [dbo].[Existencia] (
    [IdExistencia]  INT IDENTITY (1, 1) NOT NULL,
    [CantidadTotal] INT NOT NULL,
    [IdTipo_Equip]  INT NULL,
    [IdDeposito]    INT NULL,
    PRIMARY KEY CLUSTERED ([IdExistencia] ASC),
    CHECK ([CantidadTotal]>=(0)),
    FOREIGN KEY ([IdDeposito]) REFERENCES [dbo].[Deposito] ([IdDeposito]),
    FOREIGN KEY ([IdTipo_Equip]) REFERENCES [dbo].[Tipo_Equipo] ([IdTipo_Equip]),
    UNIQUE NONCLUSTERED ([IdDeposito] ASC),
    UNIQUE NONCLUSTERED ([IdTipo_Equip] ASC)
);

