CREATE TABLE [dbo].[Equipo] (
    [IdEquipo]    INT          IDENTITY (1, 1) NOT NULL,
    [NumSerie]    VARCHAR (20) NOT NULL,
    [NombreEquip] VARCHAR (60) NOT NULL,
    [ModeloEquip] VARCHAR (50) NOT NULL,
    [MarcaEquip]  VARCHAR (50) NOT NULL,
    [Anio]        SMALLINT     DEFAULT (datepart(year,getdate())) NOT NULL,
    [TipoEquipo]  VARCHAR (50) NOT NULL,
    [Estado]      VARCHAR (50) NOT NULL,
    [Grupo]       VARCHAR (50) NOT NULL,
    [Precio]      DECIMAL (12, 2) DEFAULT (0) NOT NULL,
    [IdDeposito]  INT          NOT NULL,
    PRIMARY KEY CLUSTERED ([IdEquipo] ASC),
    CHECK ([Anio]<=datepart(year,getdate())),
    CHECK ([Precio]>=(0)),
    FOREIGN KEY ([IdDeposito]) REFERENCES [dbo].[Deposito] ([IdDeposito]),
    UNIQUE NONCLUSTERED ([NumSerie] ASC)
);

