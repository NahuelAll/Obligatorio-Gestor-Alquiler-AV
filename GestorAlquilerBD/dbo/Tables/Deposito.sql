CREATE TABLE [dbo].[Deposito] (
    [IdDeposito] INT           IDENTITY (1, 1) NOT NULL,
    [NombreDepo] VARCHAR (80)  NOT NULL,
    [Direccion]  VARCHAR (150) NOT NULL,
    [TelDepo]    VARCHAR (20)  NOT NULL,
    PRIMARY KEY CLUSTERED ([IdDeposito] ASC),
    UNIQUE NONCLUSTERED ([TelDepo] ASC)
);

