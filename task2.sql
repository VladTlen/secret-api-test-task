-- Задание 2. Сколько потратил в 2005 году каждый из членов семьи

-- Допущения:
--	2005 год задаётся полуинтервалом
--	Date >= '2005-01-01T00:00:00' AND Date < '2006-01-01T00:00:00',
--	поэтому 31 декабря 2005 года попадает в выборку целиком

CREATE TABLE FamilyMembers
(
    [Id]       INT            NOT NULL PRIMARY KEY, -- ключ
    [Status]   NVARCHAR(255)  NOT NULL,             -- статус
    [Name]     NVARCHAR(1024) NOT NULL,             -- имя
    [Birthday] DATETIME       NOT NULL              -- день рождения
);

CREATE TABLE Payments
(
    [Id]             INT      NOT NULL PRIMARY KEY, -- ключ
    [FamilyMemberId] INT      NOT NULL,             -- внешний ключ на FamilyMembers
    [Amount]         INT      NOT NULL,             -- количество купленного товара
    [UnitPrice]      INT      NOT NULL,             -- цена за единицу товара
    [Date]           DATETIME NOT NULL              -- дата покупки
);

-- Тестовые данные
INSERT INTO FamilyMembers ([Id], [Status], [Name], [Birthday]) VALUES
    (1, N'отец',    N'Иван',   '19650101'),
    (2, N'мать',    N'Мария',  '19680701'),
    (3, N'дочь',    N'Анна',   '20020309'),
    (4, N'бабушка', N'Ольга',  '19400101'); -- в 2005 году ничего не покупала

INSERT INTO Payments ([Id], [FamilyMemberId], [Amount], [UnitPrice], [Date]) VALUES
    (1, 1, 2, 100, '20050501'),                  -- Иван, 2005: 2 * 100 = 200
    (2, 1, 1, 500, '20060115'),                  -- Иван, 2006: в выборку не входит
    (3, 2, 3,  20, '2005-12-31T23:59:59'),       -- Мария, 2005: 3 * 20 = 60 (граница года включена)
    (4, 3, 0,  10, '20050601');                  -- Анна, 2005: 0 * 10 = 0 -> ничего не потратила

-- Итоговый запрос
SELECT
    fm.Name,
    SUM(p.Amount * p.UnitPrice) as TotalSpent
FROM FamilyMembers as fm
INNER JOIN Payments as p
    on p.FamilyMemberId = fm.Id
WHERE p.Date >= '20050101' AND p.Date < '20060101'
GROUP BY fm.Id, fm.Name
HAVING SUM(p.Amount * p.UnitPrice) > 0
ORDER BY fm.Name;

-- Ожидаемый результат:
--   Name    TotalSpent
--   Иван    200
--   Мария   60
-- Анны нет (сумма за 2005 год = 0), Ольги нет (нет платежей в 2005 году)
