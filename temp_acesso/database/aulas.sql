USE AcademiaDB;
GO

-- Cronograma de aulas do site (DiaSemana: 0 = domingo ... 6 = sábado)
CREATE TABLE Aulas (
    AulaId INT IDENTITY PRIMARY KEY,
    PersonalId INT NOT NULL,
    Modalidade NVARCHAR(60) NOT NULL,
    Unidade NVARCHAR(60) NOT NULL,
    DiaSemana INT NOT NULL CHECK (DiaSemana BETWEEN 0 AND 6),
    Hora TIME(0) NOT NULL,
    Vagas INT NOT NULL,
    Ativo BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (PersonalId) REFERENCES Personais(PersonalId)
);
GO

-- Exemplo (usa o primeiro personal cadastrado). Repita com outros dias e horários.
INSERT INTO Aulas (PersonalId, Modalidade, Unidade, DiaSemana, Hora, Vagas)
SELECT TOP 1 PersonalId, 'Funcional', 'Centro', 1, '06:00', 20 FROM Personais;
GO
