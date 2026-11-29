CREATE TABLE [dbo].[Tipo_Equipo] (
    [IdTipo_Equip] INT          IDENTITY (1, 1) NOT NULL,
    [Nombre]       VARCHAR (60) NULL,
    [Categoria]    VARCHAR (3)  NOT NULL,
    PRIMARY KEY CLUSTERED ([IdTipo_Equip] ASC),
    CHECK ([categoria]='OTR' OR [categoria]='CAB' OR [categoria]='EST' OR [categoria]='CAM' OR [categoria]='LUZ' OR [categoria]='PAN' OR [categoria]='PRO' OR [categoria]='CNS' OR [categoria]='MIC' OR [categoria]='PAR')
);

