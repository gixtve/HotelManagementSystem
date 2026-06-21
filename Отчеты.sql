USE ИСГК;
GO

--Представление текущие статусы
CREATE OR ALTER VIEW vw_СеткаНомеров
AS
SELECT 
    Н.ID_номера,
    К.Название AS [Корпус],
    Н.Номер_комнаты AS [Номер],
    КН.Название AS [Категория],
    Н.Этаж,
    КН.Базовая_цена AS [Цена за сутки],
    CASE 
        WHEN EXISTS (
    SELECT 1 FROM Бронирование Б 
    WHERE Б.ID_номера = Н.ID_номера 
      AND GETDATE() BETWEEN DATEADD(day, 1, Б.Дата_заезда) AND Б.Дата_выезда
      AND EXISTS (SELECT 1 FROM Подтвержденные_брони ПБ WHERE ПБ.ID_бронирования = Б.ID_бронирования)
) THEN N'Занят'
        WHEN EXISTS (
            SELECT 1 FROM Бронирование Б 
            WHERE Б.ID_номера = Н.ID_номера 
              AND Б.Дата_выезда <= GETDATE() 
              AND DATEADD(hour, 2, Б.Дата_выезда) > GETDATE()
              AND EXISTS (SELECT 1 FROM Подтвержденные_брони ПБ WHERE ПБ.ID_бронирования = Б.ID_бронирования)
        ) THEN N'На уборке'
        WHEN EXISTS (
            SELECT 1 FROM Бронирование Б 
            WHERE Б.ID_номера = Н.ID_номера 
              AND Б.Дата_заезда > GETDATE()
              AND NOT EXISTS (SELECT 1 FROM Отмена WHERE ID_бронирования = Б.ID_бронирования)
        ) THEN N'Забронирован'
        ELSE N'Свободен'
    END AS [Текущий статус]
FROM Номер Н
INNER JOIN Корпус К ON Н.ID_корпуса = К.ID_корпуса
INNER JOIN Категория_номера КН ON Н.ID_категории = КН.ID_категории;
GO

--Представление: «Популярность категорий»
CREATE OR ALTER VIEW vw_ПопулярностьКатегорий
AS
SELECT 
    КН.Название AS [Категория],
    COUNT(Б.ID_бронирования) AS [Количество бронирований]
FROM Категория_номера КН
LEFT JOIN Номер Н ON КН.ID_категории = Н.ID_категории
LEFT JOIN Бронирование Б ON Н.ID_номера = Б.ID_номера
GROUP BY КН.Название;
GO

-- Представление: «Доходы по корпусам»
CREATE OR ALTER VIEW vw_ДоходыПоКорпусам
AS
WITH IncomeData AS (
    SELECT 
        К.ID_корпуса,
        К.Название AS Корпус,
        ISNULL(SUM(DATEDIFF(day, Б.Дата_заезда, Б.Дата_выезда) * КН.Базовая_цена), 0) AS Доход_от_проживания,
        ISNULL((
            SELECT SUM(У.Цена)
            FROM Оказанная_услуга ОУ
            JOIN Услуга У ON ОУ.ID_услуги = У.ID_услуги
            JOIN Бронирование Б2 ON ОУ.ID_бронирования = Б2.ID_бронирования
            JOIN Номер Н2 ON Б2.ID_номера = Н2.ID_номера
            WHERE Н2.ID_корпуса = К.ID_корпуса
        ), 0) AS Доход_от_услуг
    FROM Корпус К
    LEFT JOIN Номер Н ON К.ID_корпуса = Н.ID_корпуса
    LEFT JOIN Бронирование Б ON Н.ID_номера = Б.ID_номера
    LEFT JOIN Категория_номера КН ON Н.ID_категории = КН.ID_категории
    GROUP BY К.ID_корпуса, К.Название
)
SELECT 
    Корпус,
    Доход_от_проживания,
    Доход_от_услуг,
    Доход_от_проживания + Доход_от_услуг AS Итого
FROM IncomeData;
GO

-- Представление: «Загрузка номеров»
CREATE OR ALTER VIEW vw_ЗагрузкаНомеров
AS
WITH RoomStatus AS (
    SELECT 
        Н.ID_номера,
        Н.ID_корпуса,
        CASE 
            WHEN EXISTS (
                SELECT 1 FROM Бронирование Б 
                WHERE Б.ID_номера = Н.ID_номера 
                  AND GETDATE() BETWEEN Б.Дата_заезда AND Б.Дата_выезда
                  AND EXISTS (SELECT 1 FROM Подтвержденные_брони ПБ WHERE ПБ.ID_бронирования = Б.ID_бронирования)
            ) THEN 1 
            ELSE 0 
        END AS IsOccupied
    FROM Номер Н
)
SELECT 
    К.Название AS [Корпус],
    COUNT(РС.ID_номера) AS [Всего номеров],
    SUM(РС.IsOccupied) AS [Занято],
    COUNT(РС.ID_номера) - SUM(РС.IsOccupied) AS [Свободно],
    CAST(ROUND(
        CAST(SUM(РС.IsOccupied) AS FLOAT) / COUNT(РС.ID_номера) * 100, 2
    ) AS DECIMAL(10,2)) AS [Процент загрузки]
FROM RoomStatus РС
JOIN Корпус К ON РС.ID_корпуса = К.ID_корпуса
GROUP BY К.Название;
GO

-- Представление: «История клиента»
CREATE OR ALTER VIEW vw_ИсторияСУслугами
AS
SELECT 
    КЛ.ID_клиента,
    КЛ.Фамилия + ' ' + КЛ.Имя + ' ' + ISNULL(КЛ.Отчество, '') AS [ФИО Клиента],
    Б.ID_бронирования,
    Б.Дата_заезда,
    Б.Дата_выезда,
    Н.Номер_комнаты,
    К.Название AS Категория,
    Ко.Название AS Корпус,
    CASE 
        WHEN EXISTS (SELECT 1 FROM Отмена WHERE ID_бронирования = Б.ID_бронирования) THEN 'Отменено'
        WHEN EXISTS (SELECT 1 FROM Подтвержденные_брони WHERE ID_бронирования = Б.ID_бронирования) 
            AND Б.Дата_заезда <= GETDATE() AND Б.Дата_выезда > GETDATE() THEN 'Заселен'
        WHEN EXISTS (SELECT 1 FROM Подтвержденные_брони WHERE ID_бронирования = Б.ID_бронирования) 
            THEN 'Подтверждено'
        WHEN Б.Дата_выезда <= GETDATE() THEN 'Завершено'
        ELSE 'Ожидает подтверждения'
    END AS Статус,
    -- УСЛУГИ (в одну строку через запятую)
    STUFF((
        SELECT ', ' + У.Название
        FROM Оказанная_услуга ОУ
        JOIN Услуга У ON ОУ.ID_услуги = У.ID_услуги
        WHERE ОУ.ID_бронирования = Б.ID_бронирования
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Услуги,
    -- СТОИМОСТЬ УСЛУГ
    ISNULL((
        SELECT SUM(У.Цена)
        FROM Оказанная_услуга ОУ
        JOIN Услуга У ON ОУ.ID_услуги = У.ID_услуги
        WHERE ОУ.ID_бронирования = Б.ID_бронирования
    ), 0) AS Стоимость_услуг
FROM Клиент КЛ
JOIN Бронирование Б ON КЛ.ID_клиента = Б.ID_клиента
JOIN Номер Н ON Б.ID_номера = Н.ID_номера
JOIN Категория_номера К ON Н.ID_категории = К.ID_категории
JOIN Корпус Ко ON Н.ID_корпуса = Ко.ID_корпуса;
GO

