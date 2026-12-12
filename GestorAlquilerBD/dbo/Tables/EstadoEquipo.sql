CREATE TABLE [dbo].[EstadoEquipo] (
    [IdEstado]    INT           IDENTITY (1, 1) NOT NULL,
    [TipoEstado]  VARCHAR (4)   NOT NULL,
    [Descripcion] VARCHAR (200) NULL,
    PRIMARY KEY CLUSTERED ([IdEstado] ASC),
    --DISP = Disponible | RESV = Reservado | PREP = Preparación | ALQD = Alquilado | MANT = Mantenimiento | FUER = Fuera de servicio
    CHECK ([TipoEstado]='FUER' OR [TipoEstado]='MANT' OR [TipoEstado]='ALQD' OR [TipoEstado]='PREP' OR [TipoEstado]='RESV' OR [TipoEstado]='DISP')
);

