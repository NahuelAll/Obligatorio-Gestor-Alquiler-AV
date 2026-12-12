CREATE TABLE [dbo].[Equipo_Contratacion] (
    [IdContrat]       INT             NOT NULL,
    [IdEquipo]        INT             NOT NULL,
    [Cantidad]        INT             NOT NULL,
    [DiasContratados] INT             NOT NULL,
    [PrecioUnitario]  DECIMAL (12, 2) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdContrat] ASC, [IdEquipo] ASC),
    CHECK ([Cantidad]>(0)),
    CHECK ([DiasContratados]>(0)),
    CHECK ([PrecioUnitario]>=(0)),
    FOREIGN KEY ([IdContrat]) REFERENCES [dbo].[Contratacion] ([IdContrat]),
    FOREIGN KEY ([IdEquipo]) REFERENCES [dbo].[Equipo] ([IdEquipo])
);

