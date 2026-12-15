CREATE DATABASE PetOrders_Koderline;
GO
USE PetOrders_Koderline;
GO


CREATE TABLE Roles (
    id int IDENTITY(1,1) NOT NULL,
    Name nvarchar(150) NOT NULL,
    CONSTRAINT PK_Roles PRIMARY KEY (id),
    CONSTRAINT UQ_Roles_Name UNIQUE (Name)
);

CREATE TABLE AppUsers (
    id int IDENTITY(1,1) NOT NULL,
    Name nvarchar(150) NOT NULL,
    Surname nvarchar(150) NOT NULL,
    Otchestvo nvarchar(150) NOT NULL,
    Login nvarchar(150) NOT NULL,
    idRole int NOT NULL,
    CONSTRAINT PK_AppUsers PRIMARY KEY (id),
    CONSTRAINT UQ_AppUsers_Login UNIQUE (Login),
    CONSTRAINT FK_AppUsers_Roles FOREIGN KEY (idRole) REFERENCES Roles(id)
);

CREATE TABLE Customers (
    id int IDENTITY(1,1) NOT NULL,
    Name nvarchar(150) NOT NULL,
    Surname nvarchar(150) NOT NULL,
    Otchestvo nvarchar(150) NOT NULL,
    CONSTRAINT PK_Customers PRIMARY KEY (id)
);

CREATE TABLE Categories (
    id int IDENTITY(1,1) NOT NULL,
    Name nvarchar(150) NOT NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (id),
    CONSTRAINT UQ_Categories_Name UNIQUE (Name)
);

CREATE TABLE Subcategories (
    id int IDENTITY(1,1) NOT NULL,
    Name nvarchar(150) NOT NULL,
    idCategory int NOT NULL,
    CONSTRAINT PK_Subcategories PRIMARY KEY (id),
    CONSTRAINT UQ_Subcategories_Name UNIQUE (Name),
    CONSTRAINT FK_Subcategories_Categories FOREIGN KEY (idCategory) REFERENCES Categories(id)
);

CREATE TABLE Products (
    id int IDENTITY(1,1) NOT NULL,
    idSubcategory int NOT NULL,
    Name nvarchar(150) NOT NULL,
    Manufacturer nvarchar(150) NOT NULL,
    Composition nvarchar(200) NOT NULL,
    Description nvarchar(max) NOT NULL,
    Price decimal(18,2) NOT NULL,
    ImagePath nvarchar(260) NULL,
    CONSTRAINT PK_Products PRIMARY KEY (id),
    CONSTRAINT FK_Products_Subcategories FOREIGN KEY (idSubcategory) REFERENCES Subcategories(id),
    CONSTRAINT CK_Products_Price CHECK (Price > 0)
);

CREATE TABLE Sizes (
    id int IDENTITY(1,1) NOT NULL,
    SizeValue nvarchar(150) NOT NULL,
    CONSTRAINT PK_Sizes PRIMARY KEY (id),
    CONSTRAINT UQ_Sizes_SizeValue UNIQUE (SizeValue)
);

CREATE TABLE ProductItems (
    id int IDENTITY(1,1) NOT NULL,
    idProduct int NOT NULL,
    idSize int NOT NULL,
    Quantity int NOT NULL,
    CONSTRAINT PK_ProductItems PRIMARY KEY (id),
    CONSTRAINT FK_ProductItems_Products FOREIGN KEY (idProduct) REFERENCES Products(id),
    CONSTRAINT FK_ProductItems_Sizes FOREIGN KEY (idSize) REFERENCES Sizes(id),
    CONSTRAINT UQ_ProductItems_Product_Size UNIQUE (idProduct, idSize),
    CONSTRAINT CK_ProductItems_Quantity CHECK (Quantity >= 0)
);

CREATE TABLE Orders (
    id int IDENTITY(1,1) NOT NULL,
    OrderDate date NOT NULL CONSTRAINT DF_Orders_OrderDate DEFAULT (GETDATE()),
    idCustomer int NOT NULL,
    idUser int NOT NULL,
    CONSTRAINT PK_Orders PRIMARY KEY (id),
    CONSTRAINT FK_Orders_Customers FOREIGN KEY (idCustomer) REFERENCES Customers(id),
    CONSTRAINT FK_Orders_AppUsers FOREIGN KEY (idUser) REFERENCES AppUsers(id)
);

CREATE TABLE OrderItems (
    id int IDENTITY(1,1) NOT NULL,
    idOrder int NOT NULL,
    idProductItem int NOT NULL,
    Quantity int NOT NULL,
    UnitPrice decimal(18,2) NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY (id),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (idOrder) REFERENCES Orders(id) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_ProductItems FOREIGN KEY (idProductItem) REFERENCES ProductItems(id),
    CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_OrderItems_UnitPrice CHECK (UnitPrice >= 0)
);
GO

-- Наполнение справочников и демонстрационными данными
INSERT INTO Roles (Name) VALUES
    (N'Администратор'),
    (N'Менеджер'),
    (N'Пользователь');

INSERT INTO Categories (Name) VALUES
    (N'Питание'),
    (N'Лакомства'),
    (N'Игрушки'),
    (N'Аксессуары и уход');

INSERT INTO Sizes (SizeValue) VALUES
    (N'85 г'),
    (N'200 г'),
    (N'400 г'),
    (N'800 г'),
    (N'1 кг'),
    (N'3 кг'),
    (N'5 кг'),
    (N'10 кг'),
    (N'S'),
    (N'M'),
    (N'L'),
    (N'1 шт.'),
    (N'Набор 2 шт.'),
    (N'Набор 3 шт.'),
    (N'Набор 6 шт.'),
    (N'250 мл'),
    (N'500 мл'),
    (N'1 л'),
    (N'Универсальный'),
    (N'1,5 л'),
    (N'2 × 250 мл'),
    (N'2 × 500 мл'),
    (N'2 × 1 л'),
    (N'2 × 1,5 л');

-- Демонстрационные пользователи: 2 администратора, 3 менеджера и 10 пользователей
INSERT INTO AppUsers (Name, Surname, Otchestvo, Login, idRole) VALUES
    (N'Анна', N'Сергеева', N'Павловна', N'a.sergeeva', 1),
    (N'Павел', N'Громов', N'Ильич', N'p.gromov', 1),
    (N'Ольга', N'Новикова', N'Андреевна', N'o.novikova', 2),
    (N'Илья', N'Фёдоров', N'Максимович', N'i.fedorov', 2),
    (N'Екатерина', N'Морозова', N'Олеговна', N'e.morozova', 2),
    (N'Борис', N'Андреев', N'Павлович', N'b.andreev', 3),
    (N'Мария', N'Кузнецова', N'Игоревна', N'm.kuznetsova', 3),
    (N'Дмитрий', N'Орлов', N'Сергеевич', N'd.orlov', 3),
    (N'Елена', N'Попова', N'Викторовна', N'e.popova', 3),
    (N'Никита', N'Волков', N'Алексеевич', N'n.volkov', 3),
    (N'Ирина', N'Павлова', N'Максимовна', N'i.pavlova', 3),
    (N'Сергей', N'Захаров', N'Петрович', N's.zakharov', 3),
    (N'Алёна', N'Филатова', N'Ильинична', N'a.filatova', 3),
    (N'Михаил', N'Тарасов', N'Юрьевич', N'm.tarasov', 3),
    (N'Ксения', N'Белова', N'Романовна', N'k.belova', 3);

INSERT INTO Customers (Name, Surname, Otchestvo) VALUES
    (N'Павел', N'Смирнов', N'Денисович'),
    (N'Марина', N'Власова', N'Ильинична'),
    (N'Артём', N'Николаев', N'Романович'),
    (N'Софья', N'Гончарова', N'Евгеньевна'),
    (N'Тимур', N'Козлов', N'Андреевич'),
    (N'Полина', N'Данилова', N'Максимовна'),
    (N'Егор', N'Макаров', N'Владимирович'),
    (N'Виктория', N'Жукова', N'Романовна'),
    (N'Кирилл', N'Белов', N'Дмитриевич'),
    (N'Алина', N'Фомина', N'Сергеевна');

INSERT INTO Subcategories (Name, idCategory) VALUES
    (N'Сухие корма', 1),
    (N'Влажные корма', 1),
    (N'Мясные лакомства', 2),
    (N'Зубные лакомства', 2),
    (N'Игрушки для кошек', 3),
    (N'Игрушки для собак', 3),
    (N'Миски и кормушки', 4),
    (N'Средства ухода', 4);

-- Демонстрационный каталог: 20 моделей товаров
INSERT INTO Products (idSubcategory, Name, Manufacturer, Composition, Description, Price, ImagePath) VALUES
    (1, N'Сухой корм для кошек с курицей', N'PetMeal', N'Курица, рис, кукуруза, витамины', N'Полнорационный сухой корм для взрослых кошек на каждый день.', 1690.00, N'img/products/product-01.png'),
    (1, N'Сухой корм для кошек с лососем', N'PetMeal', N'Лосось, рис, овощная клетчатка, витамины', N'Сухой корм с рыбой для взрослых кошек.', 1890.00, N'img/products/product-02.png'),
    (1, N'Сухой корм для собак с говядиной', N'DogBalance', N'Говядина, злаки, овощи, витаминный комплекс', N'Ежедневный рацион для взрослых собак средних пород.', 2490.00, N'img/products/product-03.png'),
    (1, N'Сухой корм для щенков с индейкой', N'DogBalance', N'Индейка, рис, рыбий жир, минералы', N'Корм для щенков в период роста.', 2790.00, N'img/products/product-04.png'),
    (2, N'Влажный корм для кошек с курицей', N'PawFood', N'Курица, мясной бульон, таурин', N'Влажный полнорационный корм для взрослых кошек.', 110.00, N'img/products/product-05.png'),
    (2, N'Влажный корм для кошек с лососем', N'PawFood', N'Лосось, мясной бульон, витамины', N'Порционный влажный корм для кошек.', 125.00, N'img/products/product-06.png'),
    (2, N'Влажный корм для собак с говядиной', N'PawFood', N'Говядина, мясной бульон, витамины', N'Консервированный корм для взрослых собак.', 220.00, N'img/products/product-07.png'),
    (2, N'Паштет для котят с индейкой', N'KittyTaste', N'Индейка, бульон, таурин, минералы', N'Нежный паштет для котят.', 180.00, N'img/products/product-08.png'),
    (3, N'Мясные полоски для собак с говядиной', N'TastyPaws', N'Говядина, растительный глицерин', N'Лакомство для поощрения собак во время прогулок и тренировок.', 390.00, N'img/products/product-09.png'),
    (3, N'Мясные кусочки для собак с курицей', N'TastyPaws', N'Курица, рисовая мука, витамины', N'Небольшие кусочки для поощрения питомца.', 350.00, N'img/products/product-10.png'),
    (4, N'Зубные палочки для собак', N'DentaPet', N'Злаки, растительные волокна, минеральные вещества', N'Жевательные лакомства для дополнительного ухода за зубами собаки.', 450.00, N'img/products/product-11.png'),
    (4, N'Зубные косточки для собак', N'DentaPet', N'Крахмал, растительные волокна, минеральные вещества', N'Лакомство для ежедневного ухода за полостью рта.', 520.00, N'img/products/product-12.png'),
    (5, N'Игрушка-мяч для кошек', N'PetPlay', N'Безопасный термопластичный материал', N'Лёгкий мяч для активных игр кошки дома.', 180.00, N'img/products/product-13.png'),
    (5, N'Дразнилка с перьями для кошек', N'PetPlay', N'Пластиковая ручка, текстиль, перья', N'Игрушка для совместной игры с кошкой.', 220.00, N'img/products/product-14.png'),
    (5, N'Игровой тоннель для кошек', N'HomePet', N'Износостойкий текстиль, гибкий каркас', N'Складной тоннель для игр и отдыха кошки.', 790.00, N'img/products/product-15.png'),
    (6, N'Резиновый мяч для собак', N'PetPlay', N'Плотная нетоксичная резина', N'Игрушка для апортировки и активных игр с собакой.', 350.00, N'img/products/product-16.png'),
    (6, N'Канат-перетяжка для собак', N'PetPlay', N'Хлопковое волокно', N'Игрушка для совместных игр и тренировки хватки.', 290.00, NULL),
    (7, N'Миска из нержавеющей стали', N'HomePet', N'Нержавеющая сталь, резиновое основание', N'Устойчивая миска для воды или корма.', 420.00, NULL),
    (7, N'Двойная миска на подставке', N'HomePet', N'Металлические чаши, металлическая подставка', N'Комплект из двух мисок для корма и воды.', 950.00, NULL),
    (8, N'Шампунь для домашних животных', N'PawCare', N'Вода, мягкие моющие компоненты, экстракт ромашки', N'Шампунь для ухода за шерстью собак и кошек.', 390.00, NULL);

-- Товарные позиции: 4 варианта для каждой модели, всего 80 позиций
INSERT INTO ProductItems (idProduct, idSize, Quantity) VALUES
    (1, 5, 10),
    (1, 6, 7),
    (1, 7, 4),
    (1, 8, 2),
    (2, 5, 10),
    (2, 6, 7),
    (2, 7, 4),
    (2, 8, 2),
    (3, 5, 10),
    (3, 6, 7),
    (3, 7, 4),
    (3, 8, 2),
    (4, 5, 1),
    (4, 6, 1),
    (4, 7, 0),
    (4, 8, 1),
    (5, 1, 10),
    (5, 2, 7),
    (5, 3, 4),
    (5, 4, 2),
    (6, 1, 10),
    (6, 2, 7),
    (6, 3, 4),
    (6, 4, 2),
    (7, 1, 10),
    (7, 2, 7),
    (7, 3, 4),
    (7, 4, 2),
    (8, 1, 10),
    (8, 2, 7),
    (8, 3, 4),
    (8, 4, 2),
    (9, 1, 1),
    (9, 2, 1),
    (9, 3, 0),
    (9, 4, 1),
    (10, 1, 10),
    (10, 2, 7),
    (10, 3, 4),
    (10, 4, 2),
    (11, 12, 10),
    (11, 13, 7),
    (11, 14, 4),
    (11, 15, 2),
    (12, 12, 1),
    (12, 13, 1),
    (12, 14, 0),
    (12, 15, 1),
    (13, 12, 10),
    (13, 13, 7),
    (13, 14, 4),
    (13, 15, 2),
    (14, 9, 10),
    (14, 10, 7),
    (14, 11, 4),
    (14, 19, 2),
    (15, 9, 10),
    (15, 10, 7),
    (15, 11, 4),
    (15, 19, 2),
    (16, 9, 1),
    (16, 10, 1),
    (16, 11, 0),
    (16, 19, 1),
    (17, 12, 10),
    (17, 13, 7),
    (17, 14, 4),
    (17, 15, 2),
    (18, 16, 10),
    (18, 17, 7),
    (18, 18, 4),
    (18, 20, 2),
    (19, 21, 10),
    (19, 22, 7),
    (19, 23, 4),
    (19, 24, 2),
    (20, 16, 1),
    (20, 17, 1),
    (20, 18, 0),
    (20, 20, 1);

-- Демонстрационные заказы: по 10 заказов за сентябрь, октябрь и ноябрь 2026 года
INSERT INTO Orders (OrderDate, idCustomer, idUser) VALUES
    ('20260902', 1, 6),
    ('20260904', 2, 7),
    ('20260908', 3, 8),
    ('20260910', 4, 9),
    ('20260915', 5, 10),
    ('20260917', 6, 11),
    ('20260921', 7, 12),
    ('20260923', 8, 13),
    ('20260925', 9, 14),
    ('20260928', 10, 15),
    ('20261001', 1, 6),
    ('20261005', 2, 7),
    ('20261007', 3, 8),
    ('20261012', 4, 9),
    ('20261014', 5, 10),
    ('20261019', 6, 11),
    ('20261021', 7, 12),
    ('20261023', 8, 13),
    ('20261027', 9, 14),
    ('20261029', 10, 15),
    ('20261103', 1, 6),
    ('20261105', 2, 7),
    ('20261109', 3, 8),
    ('20261111', 4, 9),
    ('20261113', 5, 10),
    ('20261117', 6, 11),
    ('20261119', 7, 12),
    ('20261123', 8, 13),
    ('20261125', 9, 14),
    ('20261128', 10, 15);

-- Позиции заказов. Цена за единицу сохраняется на момент оформления заказа.
INSERT INTO OrderItems (idOrder, idProductItem, Quantity, UnitPrice) VALUES
    (1, 1, 1, 1267.50),
    (1, 22, 2, 93.75),
    (2, 6, 2, 1417.50),
    (2, 27, 1, 165.00),
    (3, 11, 1, 1867.50),
    (3, 32, 2, 135.00),
    (4, 16, 2, 2092.50),
    (4, 33, 1, 292.50),
    (5, 17, 1, 82.50),
    (5, 38, 2, 262.50),
    (6, 2, 2, 1267.50),
    (6, 23, 1, 93.75),
    (7, 7, 1, 1417.50),
    (7, 28, 2, 165.00),
    (8, 12, 2, 1867.50),
    (8, 29, 1, 135.00),
    (9, 13, 1, 2092.50),
    (9, 34, 2, 292.50),
    (10, 18, 2, 82.50),
    (10, 39, 1, 262.50),
    (11, 3, 1, 1690.00),
    (11, 8, 2, 1890.00),
    (12, 12, 2, 2490.00),
    (12, 13, 1, 2790.00),
    (13, 17, 1, 110.00),
    (13, 22, 2, 125.00),
    (14, 26, 2, 220.00),
    (14, 31, 1, 180.00),
    (15, 43, 1, 337.50),
    (15, 48, 2, 390.00),
    (16, 4, 2, 1690.00),
    (16, 5, 1, 1890.00),
    (17, 9, 1, 2490.00),
    (17, 14, 2, 2790.00),
    (18, 18, 2, 110.00),
    (18, 23, 1, 125.00),
    (19, 27, 1, 220.00),
    (19, 32, 2, 180.00),
    (20, 44, 2, 337.50),
    (20, 45, 1, 390.00),
    (21, 1, 1, 1690.00),
    (21, 10, 2, 2490.00),
    (22, 6, 2, 1890.00),
    (22, 15, 1, 2790.00),
    (23, 19, 1, 110.00),
    (23, 24, 2, 125.00),
    (24, 52, 2, 135.00),
    (24, 53, 1, 165.00),
    (25, 1, 1, 1690.00),
    (25, 18, 2, 110.00),
    (26, 2, 2, 1690.00),
    (26, 11, 1, 2490.00),
    (27, 7, 1, 1890.00),
    (27, 16, 2, 2790.00),
    (28, 20, 2, 110.00),
    (28, 21, 1, 125.00),
    (29, 49, 1, 135.00),
    (29, 54, 2, 165.00),
    (30, 2, 2, 1690.00),
    (30, 19, 1, 110.00);
GO
