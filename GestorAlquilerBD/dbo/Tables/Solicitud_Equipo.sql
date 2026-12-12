CREATE TABLE [dbo].[Table1]
(
	IdSolicitud int,
	IdEquipo int,
	CantidadRequerida int not null,
	primary key(IdSolicitud, IdEquipo),
	foreign key(IdSolicitud) references Solicitud(IdSolicitud),
	foreign key(IdEquipo) references Equipo(IdEquipo)
)
