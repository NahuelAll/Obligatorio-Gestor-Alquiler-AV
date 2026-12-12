CREATE TABLE [dbo].[Devolucion] (
    [IdDevolucion]     INT           IDENTITY (1, 1) NOT NULL,
    [Fecha]            DATE          NOT NULL,
    [MetodoDevolucion] CHAR (1)      NOT NULL,
    [Observacion]      VARCHAR (250) NULL,
    [IdContrat]        INT           NOT NULL,
    PRIMARY KEY CLUSTERED ([IdDevolucion] ASC),
    CHECK ([MetodoDevolucion]='S' OR [MetodoDevolucion]='E' OR [MetodoDevolucion]='D'),
    FOREIGN KEY ([IdContrat]) REFERENCES [dbo].[Contratacion] ([IdContrat]),
    UNIQUE NONCLUSTERED ([IdContrat] ASC)
);