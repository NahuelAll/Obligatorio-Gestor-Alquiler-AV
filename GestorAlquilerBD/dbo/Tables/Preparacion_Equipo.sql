CREATE TABLE [dbo].[Preparacion_Equipo] (
    [IdPreparacion] INT           NOT NULL,
    [IdEquipo]      INT           NOT NULL,
    [Motivo]        VARCHAR (100) NULL,
    [FechaAsignada] DATE          DEFAULT (getdate()) NOT NULL,
    [Estado]        VARCHAR (50)  NULL,
    PRIMARY KEY CLUSTERED ([IdPreparacion] ASC, [IdEquipo] ASC),
    CHECK ([FechaAsignada]>= CAST(GETDATE() AS DATE)),

    FOREIGN KEY ([IdEquipo]) REFERENCES [dbo].[Equipo] ([IdEquipo]),
    FOREIGN KEY ([IdPreparacion]) REFERENCES [dbo].[Preparacion] ([IdPreparacion])
);

