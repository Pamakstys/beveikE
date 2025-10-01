#@(#) script.ddl

DROP TABLE IF EXISTS Mokėjimas;
DROP TABLE IF EXISTS Grąžinimas;
DROP TABLE IF EXISTS Bauda;
DROP TABLE IF EXISTS turi;
DROP TABLE IF EXISTS mėgsta;
DROP TABLE IF EXISTS rašo;
DROP TABLE IF EXISTS Užsakymas;
DROP TABLE IF EXISTS Komentaras;
DROP TABLE IF EXISTS Inventoriaus_papildymas;
DROP TABLE IF EXISTS Atsakymo_variantas;
DROP TABLE IF EXISTS Knyga;
DROP TABLE IF EXISTS Klausimas;
DROP TABLE IF EXISTS patinka;
DROP TABLE IF EXISTS domisi;
DROP TABLE IF EXISTS Lentyna;
DROP TABLE IF EXISTS Atsakymas;
DROP TABLE IF EXISTS Apklausa;
DROP TABLE IF EXISTS Klientas;
DROP TABLE IF EXISTS Darbuotojas;
DROP TABLE IF EXISTS Administratorius;
DROP TABLE IF EXISTS Žanras;
DROP TABLE IF EXISTS Užsakymo_būsena;
DROP TABLE IF EXISTS Papildymo_būsena;
DROP TABLE IF EXISTS Naudotojas;
DROP TABLE IF EXISTS Knygos_statusas;
DROP TABLE IF EXISTS Grąžinimo_būsena;
DROP TABLE IF EXISTS Baudos_tipas;
DROP TABLE IF EXISTS Autorius;

CREATE TABLE Autorius
(
	vardas varchar (255),
	pavardė varchar (255),
	id_Autorius integer,
	PRIMARY KEY(id_Autorius)
);

CREATE TABLE Baudos_tipas
(
	id_Baudos_tipas integer,
	name varchar(64) NOT NULL,
	PRIMARY KEY(id_Baudos_tipas)
);
INSERT INTO Baudos_tipas(id_Baudos_tipas, name) VALUES(1, 'Sugadinta_knyga');
INSERT INTO Baudos_tipas(id_Baudos_tipas, name) VALUES(2, 'Vėluojama_grąžinti');

CREATE TABLE Grąžinimo_būsena
(
	id_Grąžinimo_būsena integer,
	name varchar(64) NOT NULL,
	PRIMARY KEY(id_Grąžinimo_būsena)
);
INSERT INTO Grąžinimo_būsena(id_Grąžinimo_būsena, name) VALUES(1, 'Tvarkinga');
INSERT INTO Grąžinimo_būsena(id_Grąžinimo_būsena, name) VALUES(2, 'Netvarkinga');
INSERT INTO Grąžinimo_būsena(id_Grąžinimo_būsena, name) VALUES(3, 'Netikrinta');

CREATE TABLE Knygos_statusas
(
	id_Knygos_statusas integer,
	name varchar(64) NOT NULL,
	PRIMARY KEY(id_Knygos_statusas)
);
INSERT INTO Knygos_statusas(id_Knygos_statusas, name) VALUES(1, 'laisva');
INSERT INTO Knygos_statusas(id_Knygos_statusas, name) VALUES(2, 'užsakyta');
INSERT INTO Knygos_statusas(id_Knygos_statusas, name) VALUES(3, 'grąžinta');
INSERT INTO Knygos_statusas(id_Knygos_statusas, name) VALUES(4, 'neužregistruota');
INSERT INTO Knygos_statusas(id_Knygos_statusas, name) VALUES(5, 'užregistruota');

CREATE TABLE Naudotojas
(
	el_paštas varchar (255),
	slaptažodis varchar (255),
	id_Naudotojas integer NOT NULL AUTO_INCREMENT,
	PRIMARY KEY(id_Naudotojas)
);

CREATE TABLE Papildymo_būsena
(
	id_Papildymo_būsena integer,
	name varchar(64) NOT NULL,
	PRIMARY KEY(id_Papildymo_būsena)
);
INSERT INTO Papildymo_būsena(id_Papildymo_būsena, name) VALUES(1, 'Atvyko');
INSERT INTO Papildymo_būsena(id_Papildymo_būsena, name) VALUES(2, 'Neatvyko');

CREATE TABLE Užsakymo_būsena
(
	id_Užsakymo_būsena integer,
	name varchar(64) NOT NULL,
	PRIMARY KEY(id_Užsakymo_būsena)
);
INSERT INTO Užsakymo_būsena(id_Užsakymo_būsena, name) VALUES(1, 'Aktyvi');
INSERT INTO Užsakymo_būsena(id_Užsakymo_būsena, name) VALUES(2, 'Laukiama');
INSERT INTO Užsakymo_būsena(id_Užsakymo_būsena, name) VALUES(3, 'Baigta');
INSERT INTO Užsakymo_būsena(id_Užsakymo_būsena, name) VALUES(4, 'Vėluojama');

CREATE TABLE Žanras
(
	pavadinimas varchar (255),
	id_Žanras integer NOT NULL AUTO_INCREMENT,
	PRIMARY KEY(id_Žanras)
);

CREATE TABLE Administratorius
(
	id_Naudotojas integer NOT NULL AUTO_INCREMENT,
	PRIMARY KEY(id_Naudotojas),
	FOREIGN KEY(id_Naudotojas) REFERENCES Naudotojas (id_Naudotojas)
);

CREATE TABLE Darbuotojas
(
	telefonas varchar (255),
	id_Naudotojas integer NOT NULL AUTO_INCREMENT,
	PRIMARY KEY(id_Naudotojas),
	FOREIGN KEY(id_Naudotojas) REFERENCES Naudotojas (id_Naudotojas)
);

CREATE TABLE Klientas
(
	vardas varchar (255),
	pavardė varchar (255),
	id_Naudotojas integer NOT NULL AUTO_INCREMENT,
	PRIMARY KEY(id_Naudotojas),
	FOREIGN KEY(id_Naudotojas) REFERENCES Naudotojas (id_Naudotojas)
);

CREATE TABLE Apklausa
(
	pavadinimas varchar (255),
	id_Apklausa integer NOT NULL AUTO_INCREMENT,
	fk_Administratoriusid_Naudotojas integer NOT NULL,
	PRIMARY KEY(id_Apklausa),
	CONSTRAINT kuria FOREIGN KEY(fk_Administratoriusid_Naudotojas) REFERENCES Administratorius (id_Naudotojas)
);

CREATE TABLE Atsakymas
(
	tekstas varchar (255),
	id_Atsakymas integer NOT NULL AUTO_INCREMENT,
	fk_Klientasid_Naudotojas integer NOT NULL,
	PRIMARY KEY(id_Atsakymas),
	CONSTRAINT pasirenka FOREIGN KEY(fk_Klientasid_Naudotojas) REFERENCES Klientas (id_Naudotojas)
);

CREATE TABLE Lentyna
(
	ilgis double,
	aukštis double,
	plotis double,
	id_Lentyna integer NOT NULL AUTO_INCREMENT,
	fk_Darbuotojasid_Naudotojas integer NOT NULL,
	PRIMARY KEY(id_Lentyna),
	CONSTRAINT sukuria FOREIGN KEY(fk_Darbuotojasid_Naudotojas) REFERENCES Darbuotojas (id_Naudotojas)
);

CREATE TABLE domisi
(
	fk_Žanrasid_Žanras integer,
	fk_Klientasid_Naudotojas integer,
	PRIMARY KEY(fk_Žanrasid_Žanras, fk_Klientasid_Naudotojas),
	CONSTRAINT domisi FOREIGN KEY(fk_Žanrasid_Žanras) REFERENCES Žanras (id_Žanras)
);

CREATE TABLE patinka
(
	fk_Autoriusid_Autorius integer,
	fk_Klientasid_Naudotojas integer,
	PRIMARY KEY(fk_Autoriusid_Autorius, fk_Klientasid_Naudotojas),
	CONSTRAINT patinka FOREIGN KEY(fk_Autoriusid_Autorius) REFERENCES Autorius (id_Autorius)
);

CREATE TABLE Klausimas
(
	tekstas varchar (255),
	id_Klausimas integer NOT NULL AUTO_INCREMENT,
	fk_Apklausaid_Apklausa integer NOT NULL,
	PRIMARY KEY(id_Klausimas, fk_Apklausaid_Apklausa),
	FOREIGN KEY(fk_Apklausaid_Apklausa) REFERENCES Apklausa (id_Apklausa)
);

CREATE TABLE Knyga
(
	pavadinimas varchar (255),
	autorius varchar (255),
	reitingas double(10,2),
	kaina double(10,2),
	likutis integer,
	ilgis double(10,2),
	aukštis double(10,2),
	plotis double(10,2),
	statusas integer,
	id_Knyga integer NOT NULL AUTO_INCREMENT,
	fk_Lentynaid_Lentyna integer,
	PRIMARY KEY(id_Knyga),
	FOREIGN KEY(statusas) REFERENCES Knygos_statusas (id_Knygos_statusas),
	FOREIGN KEY(fk_Lentynaid_Lentyna) REFERENCES Lentyna (id_Lentyna)
);

CREATE TABLE Atsakymo_variantas
(
	tekstas varchar (255),
	id_Atsakymo_variantas integer NOT NULL AUTO_INCREMENT,
	fk_Atsakymasid_Atsakymas integer,
	fk_Klausimasid_Klausimas integer NOT NULL,
	fk_Klausimasfk_Apklausaid_Apklausa integer NOT NULL,
	PRIMARY KEY(id_Atsakymo_variantas),
	CONSTRAINT priskiriami FOREIGN KEY(fk_Atsakymasid_Atsakymas) REFERENCES Atsakymas (id_Atsakymas),
	CONSTRAINT pateikia FOREIGN KEY(fk_Klausimasid_Klausimas, fk_Klausimasfk_Apklausaid_Apklausa) REFERENCES Klausimas (id_Klausimas, fk_Apklausaid_Apklausa)
);

CREATE TABLE Inventoriaus_papildymas
(
	užsakymo_data date,
	būsena integer,
	id_Inventoriaus_papildymas integer NOT NULL AUTO_INCREMENT,
	fk_Administratoriusid_Naudotojas integer NOT NULL,
	fk_Knygaid_Knyga integer NOT NULL,
	PRIMARY KEY(id_Inventoriaus_papildymas),
	FOREIGN KEY(būsena) REFERENCES Papildymo_būsena (id_Papildymo_būsena),
	CONSTRAINT užsakomas FOREIGN KEY(fk_Administratoriusid_Naudotojas) REFERENCES Administratorius (id_Naudotojas),
	CONSTRAINT priklauso FOREIGN KEY(fk_Knygaid_Knyga) REFERENCES Knyga (id_Knyga)
);

CREATE TABLE Komentaras
(
	tekstas varchar (255),
	id_Komentaras integer NOT NULL AUTO_INCREMENT,
	fk_Knygaid_Knyga integer NOT NULL,
	fk_Klientasid_Naudotojas integer NOT NULL,
	PRIMARY KEY(id_Komentaras),
	CONSTRAINT turi FOREIGN KEY(fk_Knygaid_Knyga) REFERENCES Knyga (id_Knyga),
	CONSTRAINT rašo FOREIGN KEY(fk_Klientasid_Naudotojas) REFERENCES Klientas (id_Naudotojas)
);

CREATE TABLE Užsakymas
(
	Užsakymo_data date,
	Ar_tinkama_būklė boolean,
	PA_data date,
	Pabaigos_data date,
	Ar_pratęstas boolean,
	būsena integer,
	id_Užsakymas integer NOT NULL AUTO_INCREMENT,
	fk_Klientasid_Naudotojas integer NOT NULL,
	fk_Knygaid_Knyga integer NOT NULL,
	PRIMARY KEY(id_Užsakymas),
	FOREIGN KEY(būsena) REFERENCES Užsakymo_būsena (id_Užsakymo_būsena),
	CONSTRAINT pateikia2 FOREIGN KEY(fk_Klientasid_Naudotojas) REFERENCES Klientas (id_Naudotojas),
	CONSTRAINT priskirta FOREIGN KEY(fk_Knygaid_Knyga) REFERENCES Knyga (id_Knyga)
);

CREATE TABLE rašo
(
	fk_Autoriusid_Autorius integer,
	fk_Knygaid_Knyga integer,
	PRIMARY KEY(fk_Autoriusid_Autorius, fk_Knygaid_Knyga),
	CONSTRAINT rašo2 FOREIGN KEY(fk_Autoriusid_Autorius) REFERENCES Autorius (id_Autorius)
);

CREATE TABLE mėgsta
(
	fk_Knygaid_Knyga integer,
	fk_Klientasid_Naudotojas integer,
	PRIMARY KEY(fk_Knygaid_Knyga, fk_Klientasid_Naudotojas),
	CONSTRAINT mėgsta FOREIGN KEY(fk_Knygaid_Knyga) REFERENCES Knyga (id_Knyga)
);

CREATE TABLE turi
(
	fk_Žanrasid_Žanras integer,
	fk_Knygaid_Knyga integer,
	PRIMARY KEY(fk_Žanrasid_Žanras, fk_Knygaid_Knyga),
	CONSTRAINT turi2 FOREIGN KEY(fk_Žanrasid_Žanras) REFERENCES Žanras (id_Žanras)
);

CREATE TABLE Bauda
(
	Suma double(10,2),
	Tipas integer,
	apmoketa boolean,
	id_Bauda integer NOT NULL AUTO_INCREMENT,
	fk_Klientasid_Naudotojas integer NOT NULL,
	fk_Užsakymasid_Užsakymas integer NOT NULL,
	PRIMARY KEY(id_Bauda),
	UNIQUE(fk_Užsakymasid_Užsakymas),
	FOREIGN KEY(Tipas) REFERENCES Baudos_tipas (id_Baudos_tipas),
	CONSTRAINT gauna FOREIGN KEY(fk_Klientasid_Naudotojas) REFERENCES Klientas (id_Naudotojas),
	CONSTRAINT priskiriama FOREIGN KEY(fk_Užsakymasid_Užsakymas) REFERENCES Užsakymas (id_Užsakymas)
);

CREATE TABLE Grąžinimas
(
	data date,
	būsena integer,
	id_Grąžinimas integer NOT NULL AUTO_INCREMENT,
	fk_Užsakymasid_Užsakymas integer NOT NULL,
	PRIMARY KEY(id_Grąžinimas),
	UNIQUE(fk_Užsakymasid_Užsakymas),
	FOREIGN KEY(būsena) REFERENCES Grąžinimo_būsena (id_Grąžinimo_būsena),
	CONSTRAINT laukia FOREIGN KEY(fk_Užsakymasid_Užsakymas) REFERENCES Užsakymas (id_Užsakymas)
);

CREATE TABLE Mokėjimas
(
	Data date,
	id_Mokėjimas integer NOT NULL AUTO_INCREMENT,
	fk_Baudaid_Bauda integer NOT NULL,
	fk_Inventoriaus_papildymasid_Inventoriaus_papildymas integer NOT NULL,
	PRIMARY KEY(id_Mokėjimas),
	UNIQUE(fk_Baudaid_Bauda),
	UNIQUE(fk_Inventoriaus_papildymasid_Inventoriaus_papildymas),
	CONSTRAINT apmoka FOREIGN KEY(fk_Baudaid_Bauda) REFERENCES Bauda (id_Bauda),
	CONSTRAINT sumokamas FOREIGN KEY(fk_Inventoriaus_papildymasid_Inventoriaus_papildymas) REFERENCES Inventoriaus_papildymas (id_Inventoriaus_papildymas)
);
