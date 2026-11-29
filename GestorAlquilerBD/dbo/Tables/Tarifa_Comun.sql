CREATE TABLE [dbo].[Tarifa_Comun] (
    [IDTarifa] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IDTarifa] ASC),
    FOREIGN KEY ([IDTarifa]) REFERENCES [dbo].[Tarifa] ([IDTarifa])
);

