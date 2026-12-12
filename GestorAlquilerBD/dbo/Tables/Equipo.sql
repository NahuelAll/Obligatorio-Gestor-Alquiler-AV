CREATE TABLE [dbo].[Equipo] (
    [IdEquipo]     INT          IDENTITY (1, 1) NOT NULL,
    [NumSerie]     VARCHAR (20) NOT NULL,
    [NombreEquip]  VARCHAR (60) NOT NULL,
    [ModeloEquip]  VARCHAR (50) NOT NULL,
    [MarcaEquip]   VARCHAR (50) NOT NULL,
    [Anio]         SMALLINT     DEFAULT (datepart(year,getdate())) NOT NULL,
    [Tipo_Equipo] VARCHAR(50)          NOT NULL,
    [Estado]     VARCHAR(50)          NOT NULL,
    [IdDeposito]   INT          NOT NULL,
    [IdCompra]     INT          
    PRIMARY KEY CLUSTERED ([IdEquipo] ASC),
    [GrupoEquip] VARCHAR(50) NOT NULL, 
    CHECK ([Anio]<=datepart(year,getdate())),
    FOREIGN KEY ([IdCompra]) REFERENCES [dbo].[Compra] ([IdCompra]),
    FOREIGN KEY ([IdDeposito]) REFERENCES [dbo].[Deposito] ([IdDeposito]),
    FOREIGN KEY ([Estado]) REFERENCES [dbo].[EstadoEquipo] ([IdEstado]),
    FOREIGN KEY ([Tipo_Equipo]) REFERENCES [dbo].[Tipo_Equipo] ([IdTipo_Equip]),
    UNIQUE NONCLUSTERED ([NumSerie] ASC)
);

