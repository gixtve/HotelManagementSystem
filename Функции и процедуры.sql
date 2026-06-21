USE ИСГК;
GO

-- Функция проверки штрафа при отмене
CREATE OR ALTER FUNCTION fn_ПроверитьШтрафПриОтмене (@ID_бронирования INT)
RETURNS TINYINT
AS
BEGIN
    DECLARE @ДатаЗаезда DATETIME;
    DECLARE @Результат TINYINT = 0;

    SELECT @ДатаЗаезда = Дата_заезда FROM Бронирование WHERE ID_бронирования = @ID_бронирования;

    IF DATEDIFF(hour, GETDATE(), @ДатаЗаезда) < 168
        SET @Результат = 1;

    RETURN @Результат;
END;
GO

-- Функция расчета чистой стоимости проживания
CREATE OR ALTER FUNCTION dbo.fn_РассчитатьСтоимостьПроживания (@ID_бронирования INT)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @Дней INT = 1;
    DECLARE @Цена DECIMAL(10,2) = 0;
    
    SELECT 
        @Дней = CASE 
            WHEN DATEDIFF(day, DATEADD(day, 1, Б.Дата_заезда), Б.Дата_выезда) <= 0 
            THEN 1 
            ELSE DATEDIFF(day, DATEADD(day, 1, Б.Дата_заезда), Б.Дата_выезда) 
        END,
        @Цена = ISNULL(КН.Базовая_цена, 0)
    FROM Бронирование Б
    INNER JOIN Номер Н ON Б.ID_номера = Н.ID_номера
    INNER JOIN Категория_номера КН ON Н.ID_категории = КН.ID_категории
    WHERE Б.ID_бронирования = @ID_бронирования;

    RETURN @Дней * @Цена;
END;
GO

CREATE FUNCTION dbo.fn_ПолучитьИтогоСчет (@ID_бронирования INT)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @СтоимостьПроживания DECIMAL(10,2) = dbo.fn_РассчитатьСтоимостьПроживания(@ID_бронирования);
    DECLARE @СтоимостьУслуг DECIMAL(10,2) = 0;
    
    SELECT @СтоимостьУслуг = ISNULL(SUM(У.Цена), 0)
    FROM Оказанная_услуга ОУ 
    JOIN Услуга У ON ОУ.ID_услуги = У.ID_услуги 
    WHERE ОУ.ID_бронирования = @ID_бронирования;
    
    RETURN @СтоимостьПроживания + @СтоимостьУслуг;
END;
GO


-- Процедура авторизации сотрудников
CREATE OR ALTER PROCEDURE sp_АвторизацияСотрудника
    @Логин NVARCHAR(30),
    @Пароль NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ХэшированныйПароль NVARCHAR(255);
    -- Исправлено на SHA2_256
    SET @ХэшированныйПароль = CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', @Пароль), 2);

    SELECT С.ID_сотрудника, С.Фамилия, С.Имя, Р.Роль, С.ID_корпуса
    FROM Сотрудник С
    INNER JOIN Роли Р ON С.ID_роли = Р.ID_роли
    WHERE С.Логин = @Логин AND С.Пароль = @ХэшированныйПароль;
END;
GO
