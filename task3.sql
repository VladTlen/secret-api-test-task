-- Задание 3. Представление People: студенты + преподаватели

-- Допущения и замечания:
-- 1. UNION ALL: сохраняются все записи, включая совпадающие ФИО
--    (одинаковые ФИО у преподавателя и студента выводятся отдельно).
-- 2. Опечатка в тз CREATE TABLE Students/Payments

CREATE TABLE Teachers
(
    [Id]         INT            NOT NULL PRIMARY KEY, -- ключ
    [FirstName]  NVARCHAR(255)  NOT NULL,             -- имя
    [MiddleName] NVARCHAR(1024) NOT NULL,             -- фамилия
    [LastName]   NVARCHAR(1024) NULL                  -- отчество
);

CREATE TABLE Students
(
    [Id]         INT            NOT NULL PRIMARY KEY, -- ключ
    [FirstName]  NVARCHAR(255)  NOT NULL,             -- имя
    [MiddleName] NVARCHAR(1024) NOT NULL,             -- фамилия
    [LastName]   NVARCHAR(1024) NULL                  -- отчество
);

-- Тестовые данные
INSERT INTO Teachers ([Id], [FirstName], [MiddleName], [LastName]) VALUES
    (1, N'Анна', N'Смирнова', N'Павловна'),
    (2, N'Иван', N'Петров',   NULL);              -- без отчества

INSERT INTO Students ([Id], [FirstName], [MiddleName], [LastName]) VALUES
    (1, N'Мария', N'Иванова', N'Сергеевна'),
    (2, N'Олег',  N'Сидоров', N''),              -- пустое отчество
    (3, N'Анна',  N'Смирнова', N'Павловна');     -- совпадающее ФИО с преподавателем

-- Итоговое решение
GO

CREATE VIEW People
AS
SELECT
    MiddleName + N' ' + FirstName +
    CASE
        WHEN LastName IS NULL OR LastName = N''
            THEN N''
        ELSE N' ' + LastName
    END AS FullName
FROM
(
    SELECT FirstName, MiddleName, LastName
    FROM Teachers

    UNION ALL

    SELECT FirstName, MiddleName, LastName
    FROM Students
) AS AllPeople;

GO

-- Все люди из представления в алфавитном порядке
SELECT FullName
FROM People
ORDER BY FullName;

-- Ожидаемый результат:
--   FullName
--   Иванова Мария Сергеевна
--   Петров Иван
--   Сидоров Олег
--   Смирнова Анна Павловна
--   Смирнова Анна Павловна
