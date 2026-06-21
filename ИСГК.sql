CREATE DATABASE ИСГК;
GO

USE ИСГК;
GO

CREATE TABLE Роли (
    ID_роли TINYINT IDENTITY(1,1) PRIMARY KEY,
    Роль NVARCHAR(50) NOT NULL
);

CREATE TABLE Класс (
    ID_класса TINYINT IDENTITY(1,1) PRIMARY KEY,
    Название NVARCHAR(50) NOT NULL
);

CREATE TABLE Корпус (
    ID_корпуса TINYINT IDENTITY(1,1) PRIMARY KEY,
    ID_класса TINYINT NOT NULL,
    Название NVARCHAR(100) NOT NULL,
    Этажность TINYINT NOT NULL,
    CONSTRAINT FK_Корпус_Класс FOREIGN KEY (ID_класса) REFERENCES Класс(ID_класса) ON DELETE CASCADE
);

CREATE TABLE Сотрудник (
    ID_сотрудника INT IDENTITY(1,1) PRIMARY KEY,
    ID_роли TINYINT NOT NULL,
    ID_корпуса TINYINT NOT NULL,
    Логин NVARCHAR(30) NOT NULL UNIQUE,
    Пароль NVARCHAR(255) NOT NULL,
    Фамилия NVARCHAR(50) NOT NULL,
    Имя NVARCHAR(50) NOT NULL,
    Отчество NVARCHAR(50),
    CONSTRAINT FK_Сотрудник_Роли FOREIGN KEY (ID_роли) REFERENCES Роли(ID_роли),
    CONSTRAINT FK_Сотрудник_Корпус FOREIGN KEY (ID_корпуса) REFERENCES Корпус(ID_корпуса)
);


CREATE TABLE Категория_номера (
    ID_категории TINYINT IDENTITY(1,1) PRIMARY KEY,
    Название NVARCHAR(50) NOT NULL,
    Вместимость TINYINT NOT NULL,
    Базовая_цена DECIMAL(10,2) NOT NULL
);


CREATE TABLE Номер (
    ID_номера INT IDENTITY(1,1) PRIMARY KEY,
    ID_корпуса TINYINT NOT NULL,
    ID_категории TINYINT NOT NULL,
    Номер_комнаты NVARCHAR(10) NOT NULL,
    Этаж TINYINT NOT NULL,
    CONSTRAINT FK_Номер_Корпус FOREIGN KEY (ID_корпуса) REFERENCES Корпус(ID_корпуса) ON DELETE CASCADE,
    CONSTRAINT FK_Номер_Категория FOREIGN KEY (ID_категории) REFERENCES Категория_номера(ID_категории)
);

CREATE TABLE Клиент (
    ID_клиента INT IDENTITY(1,1) PRIMARY KEY,
    Фамилия NVARCHAR(50) NOT NULL,
    Имя NVARCHAR(50) NOT NULL,
    Отчество NVARCHAR(50),
    email NVARCHAR(100),
    Телефон NVARCHAR(20) NOT NULL,
    Паспортные_данные NVARCHAR(20) NOT NULL UNIQUE,
    Дата_регистрации DATE NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Бронирование (
    ID_бронирования INT IDENTITY(1,1) PRIMARY KEY,
    ID_номера INT NOT NULL,
    ID_клиента INT NOT NULL,
    Дата_заезда DATETIME NOT NULL,
    Дата_выезда DATETIME NOT NULL,
    Дата_бронирования DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Бронирование_Номер FOREIGN KEY (ID_номера) REFERENCES Номер(ID_номера),
    CONSTRAINT FK_Бронирование_Клиент FOREIGN KEY (ID_клиента) REFERENCES Клиент(ID_клиента)
);

CREATE TABLE Отмена (
    ID_бронирования INT PRIMARY KEY,
    Дата_отмены DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Отмена_Бронирование FOREIGN KEY (ID_бронирования) REFERENCES Бронирование(ID_бронирования) ON DELETE CASCADE
);

CREATE TABLE Услуга (
    ID_услуги INT IDENTITY(1,1) PRIMARY KEY,
    Название NVARCHAR(100) NOT NULL,
    Цена DECIMAL(10,2) NOT NULL
);

CREATE TABLE Услуги_корпуса (
    ID_корпуса TINYINT NOT NULL,
    ID_услуги INT NOT NULL,
    PRIMARY KEY (ID_корпуса, ID_услуги),
    CONSTRAINT FK_УК_Корпус FOREIGN KEY (ID_корпуса) REFERENCES Корпус(ID_корпуса) ON DELETE CASCADE,
    CONSTRAINT FK_УК_Услуга FOREIGN KEY (ID_услуги) REFERENCES Услуга(ID_услуги) ON DELETE CASCADE
);

CREATE TABLE Оказанная_услуга (
    ID_оказания INT IDENTITY(1,1) PRIMARY KEY,
    ID_услуги INT NOT NULL,
    ID_корпуса TINYINT NOT NULL,
    ID_бронирования INT NOT NULL,
    CONSTRAINT FK_ОУ_Бронирование FOREIGN KEY (ID_бронирования) REFERENCES Бронирование(ID_бронирования) ON DELETE CASCADE,
    CONSTRAINT FK_ОУ_Услуги_Корпуса FOREIGN KEY (ID_корпуса, ID_услуги) REFERENCES Услуги_корпуса(ID_корпуса, ID_услуги)
);

CREATE TABLE Подтвержденные_брони (
    ID_подтверждения INT IDENTITY(1,1) PRIMARY KEY,
    ID_бронирования INT NOT NULL UNIQUE, -- одна бронь может быть подтверждена один раз
    Дата_подтверждения DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Подтверждение_Бронирование FOREIGN KEY (ID_бронирования) REFERENCES Бронирование(ID_бронирования)
);

GO