CREATE TABLE [dbo].[Tipo_Equipo] (
    [IdTipo_Equip] INT          IDENTITY (1, 1) NOT NULL,
    [Nombre]       VARCHAR (60) NULL,
    [Categoria]    VARCHAR (3)  NOT NULL,
    PRIMARY KEY CLUSTERED ([IdTipo_Equip] ASC),
    CHECK ([Categoria]='OTR' OR [Categoria]='CAB' OR [Categoria]='EST' OR [Categoria]='CAM' OR [Categoria]='LUZ' OR [Categoria]='PAN' OR [Categoria]='PRO' OR [Categoria]='CNS' OR [Categoria]='MIC' OR [Categoria]='PAR')
);

