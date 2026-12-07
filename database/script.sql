CREATE DATABASE AcademiaDB;
GO

USE AcademiaDB;
GO

-- 1. PLANOS
CREATE TABLE Planos (
    PlanoId INT IDENTITY PRIMARY KEY,
    Nome NVARCHAR(80) NOT NULL,
    ValorMensal DECIMAL(10,2) NOT NULL,
    DuracaoMeses INT NOT NULL,
    Ativo BIT DEFAULT 1
);

-- 2. PERSONAIS
CREATE TABLE Personais (
    PersonalId INT IDENTITY PRIMARY KEY,
    UsuarioId NVARCHAR(450) NOT NULL UNIQUE,
    Nome NVARCHAR(120) NOT NULL,
    Cref NVARCHAR(20) NOT NULL UNIQUE,
    Especialidade NVARCHAR(100),
    Ativo BIT DEFAULT 1,

    FOREIGN KEY (UsuarioId)
        REFERENCES AspNetUsers(Id)
);

-- 3. ALUNOS
CREATE TABLE Alunos (
    AlunoId INT IDENTITY PRIMARY KEY,
    UsuarioId NVARCHAR(450) NOT NULL UNIQUE,
    Nome NVARCHAR(120) NOT NULL,
    Cpf CHAR(11) NOT NULL UNIQUE,
    Telefone NVARCHAR(20),
    PlanoId INT NOT NULL,
    DataMatricula DATE DEFAULT GETDATE(),
    Ativo BIT DEFAULT 1,

    FOREIGN KEY (UsuarioId)
        REFERENCES AspNetUsers(Id),

    FOREIGN KEY (PlanoId)
        REFERENCES Planos(PlanoId)
);

-- 4. VÍNCULO ENTRE PERSONAL E ALUNO
CREATE TABLE PersonalAlunos (
    PersonalId INT NOT NULL,
    AlunoId INT NOT NULL,
    Ativo BIT DEFAULT 1,

    PRIMARY KEY (PersonalId, AlunoId),

    FOREIGN KEY (PersonalId)
        REFERENCES Personais(PersonalId),

    FOREIGN KEY (AlunoId)
        REFERENCES Alunos(AlunoId)
);

-- 5. EXERCÍCIOS
CREATE TABLE Exercicios (
    ExercicioId INT IDENTITY PRIMARY KEY,
    Nome NVARCHAR(100) NOT NULL,
    GrupoMuscular NVARCHAR(60) NOT NULL,
    Descricao NVARCHAR(300),
    Ativo BIT DEFAULT 1
);

-- 6. FICHAS DE TREINO
CREATE TABLE FichasTreino (
    FichaId INT IDENTITY PRIMARY KEY,
    AlunoId INT NOT NULL,
    PersonalId INT NOT NULL,
    CriadoPorUsuarioId NVARCHAR(450) NOT NULL,
    Titulo NVARCHAR(100) NOT NULL,
    DataCriacao DATETIME2 DEFAULT GETDATE(),
    Ativa BIT DEFAULT 1,

    FOREIGN KEY (AlunoId)
        REFERENCES Alunos(AlunoId),

    FOREIGN KEY (PersonalId)
        REFERENCES Personais(PersonalId),

    FOREIGN KEY (CriadoPorUsuarioId)
        REFERENCES AspNetUsers(Id),

    FOREIGN KEY (PersonalId, AlunoId)
        REFERENCES PersonalAlunos(PersonalId, AlunoId)
);

-- 7. DIAS DE TREINO
CREATE TABLE DiasTreino (
    DiaTreinoId INT IDENTITY PRIMARY KEY,
    FichaId INT NOT NULL,
    Nome NVARCHAR(50) NOT NULL,
    Ordem INT NOT NULL,

    FOREIGN KEY (FichaId)
        REFERENCES FichasTreino(FichaId)
        ON DELETE CASCADE
);

-- 8. EXERCÍCIOS DA FICHA
CREATE TABLE FichaExercicios (
    FichaExercicioId INT IDENTITY PRIMARY KEY,
    DiaTreinoId INT NOT NULL,
    ExercicioId INT NOT NULL,
    Series INT NOT NULL,
    Repeticoes NVARCHAR(30) NOT NULL,
    CargaKg DECIMAL(7,2),
    IntervaloSegundos INT,

    FOREIGN KEY (DiaTreinoId)
        REFERENCES DiasTreino(DiaTreinoId)
        ON DELETE CASCADE,

    FOREIGN KEY (ExercicioId)
        REFERENCES Exercicios(ExercicioId)
);
GO