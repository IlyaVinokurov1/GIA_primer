-- Создание базы данных
CREATE DATABASE ShoeStore1;
GO

USE ShoeStore1;
GO

-- 1. Таблица ролей
CREATE TABLE Roles (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50) NOT NULL
);

-- 2. Таблица пользователей
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Login NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    RoleId INT FOREIGN KEY REFERENCES Roles(Id) DEFAULT 4  -- по умолчанию Guest
);

-- 3. Таблица категорий
CREATE TABLE Categories (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL
);

-- 4. Таблица производителей
CREATE TABLE Manufacturers (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL
);

-- 5. Таблица товаров
CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    CategoryId INT FOREIGN KEY REFERENCES Categories(Id),
    ManufacturerId INT FOREIGN KEY REFERENCES Manufacturers(Id),
    Description NVARCHAR(500),
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    Discount DECIMAL(5,2) NOT NULL DEFAULT 0 CHECK (Discount BETWEEN 0 AND 100),
    Quantity INT NOT NULL DEFAULT 0 CHECK (Quantity >= 0)
);

-- ========== ВСТАВКА ДАННЫХ ==========

-- Роли
INSERT INTO Roles (Name) VALUES 
('Admin'),
('Manager'),
('Client'),
('Guest');

-- Пользователи
INSERT INTO Users (Login, Password, FullName, RoleId) VALUES 
('admin', 'admin', 'Администратор Иванов', 1),
('manager', 'manager', 'Менеджер Петров', 2),
('client', 'client', 'Клиент Сидоров', 3),
('guest', '', 'Гость', 4);

-- Категории
INSERT INTO Categories (Name) VALUES 
('Кроссовки'),
('Ботинки'),
('Сандалии'),
('Туфли'),
('Сапоги');

-- Производители
INSERT INTO Manufacturers (Name) VALUES 
('Nike'),
('Adidas'),
('Reebok'),
('Puma'),
('Timberland'),
('ECCO');

-- Товары
INSERT INTO Products (Name, CategoryId, ManufacturerId, Description, Price, Discount, Quantity) VALUES
('Air Max 90', 1, 1, 'Классические кроссовки Nike Air Max 90', 12000, 20, 15),
('Superstar', 1, 2, 'Легендарные Adidas Superstar', 9000, 10, 8),
('Classic Leather', 1, 3, 'Ретро кроссовки Reebok', 8000, 5, 3),
('Timberland Premium', 2, 5, 'Зимние ботинки Timberland', 15000, 0, 0),
('Slide Sandal', 3, 1, 'Домашние сандалии Nike', 3000, 0, 20),
('Oxford Shoes', 4, 4, 'Классические туфли Puma', 7000, 15, 5),
('Winter Boots', 5, 5, 'Теплые зимние сапоги', 12000, 25, 2),
('Ultraboost', 1, 2, 'Беговые кроссовки Adidas', 16000, 30, 10),
('Ventilator', 1, 3, 'Reebok Ventilator', 7500, 8, 4),
('Dress Shoes', 4, 6, 'Элегантные туфли ECCO', 11000, 0, 7),
('Chelsea Boots', 5, 6, 'Модные челси', 13500, 12, 1),
('Air Force 1', 1, 1, 'Nike Air Force 1', 11000, 18, 12);