CREATE TABLE [dbo].[Equipo_Traslado] (
    [IdTraslado] INT NOT NULL,
    [IdEquipo]   INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IdTraslado] ASC, [IdEquipo] ASC),
    FOREIGN KEY ([IdEquipo]) REFERENCES [dbo].[Equipo] ([IdEquipo]),
    FOREIGN KEY ([IdTraslado]) REFERENCES [dbo].[Traslado] ([IdTraslado])
);

