```sql
USE AcademiaDB;
GO

-------------------------------------------------------
-- 1. PLANOS
-------------------------------------------------------

INSERT INTO Planos
    (Nome, ValorMensal, DuracaoMeses, Ativo)
VALUES
    ('Plano Mensal', 99.90, 1, 1),
    ('Plano Trimestral', 89.90, 3, 1),
    ('Plano Semestral', 79.90, 6, 1),
    ('Plano Anual', 69.90, 12, 1),
    ('Plano Experimental', 49.90, 1, 0),
    ('Plano Premium', 129.90, 1, 1);


-------------------------------------------------------
-- 2. EXERCÍCIOS
-------------------------------------------------------

INSERT INTO Exercicios
    (Nome, GrupoMuscular, Descricao, Ativo)
VALUES

-- PEITO
('Supino Reto', 'Peito', 'Desenvolvimento do peitoral.', 1),
('Supino Inclinado', 'Peito', 'Desenvolvimento do peitoral superior.', 1),
('Supino Declinado', 'Peito', 'Exercício para região inferior do peitoral.', 1),
('Crucifixo', 'Peito', 'Exercício de isolamento para peitoral.', 1),
('Crossover', 'Peito', 'Exercício de isolamento utilizando polias.', 1),
('Flexão de Braço', 'Peito', 'Exercício com peso corporal.', 1),

-- COSTAS
('Puxada Frontal', 'Costas', 'Exercício para dorsais.', 1),
('Puxada Alta', 'Costas', 'Exercício para musculatura dorsal.', 1),
('Remada Curvada', 'Costas', 'Exercício para espessura das costas.', 1),
('Remada Baixa', 'Costas', 'Exercício para região média das costas.', 1),
('Remada Unilateral', 'Costas', 'Exercício unilateral para dorsais.', 1),
('Levantamento Terra', 'Costas', 'Exercício composto para cadeia posterior.', 1),

-- OMBROS
('Desenvolvimento', 'Ombros', 'Exercício para deltoides.', 1),
('Elevação Lateral', 'Ombros', 'Exercício para deltoide lateral.', 1),
('Elevação Frontal', 'Ombros', 'Exercício para deltoide anterior.', 1),
('Crucifixo Inverso', 'Ombros', 'Exercício para deltoide posterior.', 1),

-- BÍCEPS
('Rosca Direta', 'Bíceps', 'Exercício para bíceps.', 1),
('Rosca Alternada', 'Bíceps', 'Exercício unilateral para bíceps.', 1),
('Rosca Martelo', 'Bíceps', 'Exercício para bíceps e braquial.', 1),
('Rosca Scott', 'Bíceps', 'Exercício de isolamento para bíceps.', 1),

-- TRÍCEPS
('Tríceps Pulley', 'Tríceps', 'Exercício para tríceps na polia.', 1),
('Tríceps Francês', 'Tríceps', 'Exercício para tríceps.', 1),
('Tríceps Testa', 'Tríceps', 'Exercício de extensão dos cotovelos.', 1),
('Mergulho', 'Tríceps', 'Exercício utilizando peso corporal.', 1),

-- PERNAS
('Agachamento Livre', 'Pernas', 'Exercício composto para membros inferiores.', 1),
('Leg Press', 'Pernas', 'Exercício para quadríceps e glúteos.', 1),
('Cadeira Extensora', 'Pernas', 'Exercício de isolamento para quadríceps.', 1),
('Mesa Flexora', 'Posterior de Coxa', 'Exercício para posteriores.', 1),
('Cadeira Flexora', 'Posterior de Coxa', 'Exercício para posteriores.', 1),
('Stiff', 'Posterior de Coxa', 'Exercício para posterior e glúteos.', 1),
('Afundo', 'Pernas', 'Exercício unilateral para membros inferiores.', 1),
('Hack Machine', 'Pernas', 'Exercício para quadríceps.', 1),

-- GLÚTEOS
('Elevação Pélvica', 'Glúteos', 'Exercício para glúteos.', 1),
('Abdução de Quadril', 'Glúteos', 'Exercício para glúteo médio.', 1),
('Coice na Polia', 'Glúteos', 'Exercício de extensão de quadril.', 1),

-- PANTURRILHAS
('Panturrilha em Pé', 'Panturrilhas', 'Exercício para panturrilhas.', 1),
('Panturrilha Sentado', 'Panturrilhas', 'Exercício para sóleo e panturrilhas.', 1),

-- ABDÔMEN
('Abdominal Supra', 'Abdômen', 'Exercício para musculatura abdominal.', 1),
('Abdominal Infra', 'Abdômen', 'Exercício para região inferior abdominal.', 1),
('Prancha', 'Abdômen', 'Exercício isométrico para o core.', 1),
('Abdominal Oblíquo', 'Abdômen', 'Exercício para músculos oblíquos.', 1);


-------------------------------------------------------
-- 3. CONSULTAS PARA CONFERÊNCIA
-------------------------------------------------------

SELECT * FROM Planos;

SELECT * FROM Exercicios
ORDER BY GrupoMuscular, Nome;

GO
```