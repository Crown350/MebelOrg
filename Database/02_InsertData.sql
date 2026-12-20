-- ============================================================
-- МебельОрг — наполнение базы данных MebelOrgDB
-- Выполнять ПОСЛЕ 01_CreateDatabase.sql
-- ============================================================

USE MebelOrgDB;
GO

-- ------------------------------------------------------------
-- Роли
-- ------------------------------------------------------------
INSERT INTO Roles (RoleName) VALUES
    (N'Администратор'),
    (N'Менеджер'),
    (N'Авторизированный клиент');
GO

-- ------------------------------------------------------------
-- Статусы заказов
-- ------------------------------------------------------------
INSERT INTO OrderStatuses (StatusName) VALUES
    (N'Новый'),
    (N'Завершен');
GO

-- ------------------------------------------------------------
-- Единицы измерения
-- ------------------------------------------------------------
INSERT INTO Units (UnitName) VALUES
    (N'шт.');
GO

-- ------------------------------------------------------------
-- Категории
-- ------------------------------------------------------------
INSERT INTO Categories (CategoryName) VALUES
    (N'Прихожая'),
    (N'Диван'),
    (N'Обувница'),
    (N'Пуф'),
    (N'Полка'),
    (N'Стул');
GO

-- ------------------------------------------------------------
-- Производители
-- ------------------------------------------------------------
INSERT INTO Manufacturers (ManufacturerName) VALUES
    (N'SVМЕБЕЛЬ'),
    (N'Мебелони'),
    (N'Инвуд'),
    (N'RIDBERG');
GO

-- ------------------------------------------------------------
-- Поставщики
-- ------------------------------------------------------------
INSERT INTO Suppliers (SupplierName) VALUES
    (N'Стройландия'),
    (N'Кромма'),
    (N'ЗолотоеРуно'),
    (N'KRYLOVMANUFACTURA');
GO

-- ------------------------------------------------------------
-- Пункты выдачи (36 штук)
-- ------------------------------------------------------------
INSERT INTO PickupPoints (Address) VALUES
    (N'420151, г. Лесной, ул. Вишневая, 32'),
    (N'125061, г. Лесной, ул. Подгорная, 8'),
    (N'630370, г. Лесной, ул. Шоссейная, 24'),
    (N'400562, г. Лесной, ул. Зеленая, 32'),
    (N'614510, г. Лесной, ул. Маяковского, 47'),
    (N'410542, г. Лесной, ул. Светлая, 46'),
    (N'620839, г. Лесной, ул. Цветочная, 8'),
    (N'443890, г. Лесной, ул. Коммунистическая, 1'),
    (N'603379, г. Лесной, ул. Спортивная, 46'),
    (N'603721, г. Лесной, ул. Гоголя, 41'),
    (N'410172, г. Лесной, ул. Северная, 13'),
    (N'614611, г. Лесной, ул. Молодежная, 50'),
    (N'454311, г.Лесной, ул. Новая, 19'),
    (N'660007, г.Лесной, ул. Октябрьская, 19'),
    (N'603036, г. Лесной, ул. Садовая, 4'),
    (N'394060, г.Лесной, ул. Фрунзе, 43'),
    (N'410661, г. Лесной, ул. Школьная, 50'),
    (N'625590, г. Лесной, ул. Коммунистическая, 20'),
    (N'625683, г. Лесной, ул. 8 Марта'),
    (N'450983, г.Лесной, ул. Комсомольская, 26'),
    (N'394782, г. Лесной, ул. Чехова, 3'),
    (N'603002, г. Лесной, ул. Дзержинского, 28'),
    (N'450558, г. Лесной, ул. Набережная, 30'),
    (N'344288, г. Лесной, ул. Чехова, 1'),
    (N'614164, г.Лесной, ул. Степная, 30'),
    (N'394242, г. Лесной, ул. Коммунистическая, 43'),
    (N'660540, г. Лесной, ул. Солнечная, 25'),
    (N'125837, г. Лесной, ул. Шоссейная, 40'),
    (N'125703, г. Лесной, ул. Партизанская, 49'),
    (N'625283, г. Лесной, ул. Победы, 46'),
    (N'614753, г. Лесной, ул. Полевая, 35'),
    (N'426030, г. Лесной, ул. Маяковского, 44'),
    (N'450375, г. Лесной ул. Клубная, 44'),
    (N'625560, г. Лесной, ул. Некрасова, 12'),
    (N'630201, г. Лесной, ул. Комсомольская, 17'),
    (N'190949, г. Лесной, ул. Мичурина, 26');
GO

-- ------------------------------------------------------------
-- Пользователи
-- RoleId: 1=Администратор, 2=Менеджер, 3=Авторизированный клиент
-- ------------------------------------------------------------
INSERT INTO Users (RoleId, FullName, Login, Password) VALUES
    (1, N'Никифорова Анна Семеновна',      N'94d5ous@gmail.com',     N'uzWC67'),
    (1, N'Стелина Евгения Петровна',       N'uth4iz@mail.com',       N'2L6KZG'),
    (1, N'Никифорова Весения Николаевна',  N'5d4zbu@tutanota.com',   N'rwVDh9'),
    (2, N'Сазонов Руслан Германович',      N'ptec8ym@yahoo.com',     N'LdNyos'),
    (2, N'Одинцов Серафим Артёмович',      N'1qz4kw@mail.com',       N'gynQMT'),
    (2, N'Старикова Елена Павловна',       N'4np6se@mail.com',       N'AtnDjr'),
    (3, N'Степанов Михаил Артёмович',      N'yzls62@outlook.com',    N'JlFRCZ'),
    (3, N'Михайлюк Анна Вячеславовна',     N'1diph5e@tutanota.com',  N'8ntwUp'),
    (3, N'Ситдикова Елена Анатольевна',    N'tjde7c@yahoo.com',      N'YOyhfR'),
    (3, N'Ворсин Петр Евгеньевич',         N'wpmrc3do@tutanota.com', N'RSbvHv');
GO

-- ------------------------------------------------------------
-- Товары
-- CategoryId: 1=Прихожая, 2=Диван, 3=Обувница, 4=Пуф, 5=Полка, 6=Стул
-- ManufacturerId: 1=SVМЕБЕЛЬ, 2=Мебелони, 3=Инвуд, 4=RIDBERG
-- SupplierId: 1=Стройландия, 2=Кромма, 3=ЗолотоеРуно, 4=KRYLOVMANUFACTURA
-- UnitId: 1=шт.
-- ------------------------------------------------------------
INSERT INTO Products (Article, ProductName, CategoryId, Description, ManufacturerId, SupplierId, Price, UnitId, StockQuantity, Discount, ImagePath)
VALUES
(
    N'А112Т4',
    N'Прихожая Фаворит 1 1420х2056х352ммм Дуб Делано/Цемент Светлый SV-М 1 шт',
    1,
    N'Удивительно функциональная и практичная прихожая Фаворит 1, обладая характерными чертами Скандинавского стиля, выглядит эффектно и способна задать тон интерьеру дома, встречая вас и ваших гостей.',
    1, 1, 9577.00, 1, 0, 10.00, N'1.JPG'
),
(
    N'G843H5',
    N'Прихожая в коридор Твист с зеркалом мебель со шкафами, 120х37х202 см',
    1,
    N'Этот стеллаж со шкафом в прихожую комнату станет отличным элементом для вашего интерьера. Мебель для дома обеспечивает удобное хранение перчаток, шапок, зонтов, сумок и других аксессуаров.',
    2, 1, 8803.00, 1, 9, 25.00, N'2.JPG'
),
(
    N'D325D4',
    N'Угловой диван Кромма Инвуд Лайт, серый двухместный диван, Velutto 32',
    2,
    N'Угловой диван Инвуд Лайт 2 - стильный и комфортный диван подойдет для комнаты любого размера.',
    3, 2, 29125.00, 1, 12, 5.00, N'3.JPG'
),
(
    N'S432T5',
    N'Обувница RIDBERG, с вешалкой, стальная, 170x60x26 см, 5 полок, вместимость до 15 пар',
    3,
    N'Обувница Ridberg с 5 полками и вешалкой - идеальное решение для организации хранения обуви в прихожей или гардеробной.',
    4, 2, 885.00, 1, 15, 15.00, N'4.JPG'
),
(
    N'F325D4',
    N'Диван, Прямой диван, Диван-кровать Сити темно-коричневый. Квест-33',
    2,
    N'Прямой диван-кровать Сити - это современное и функциональное решение для вашего дома.',
    3, 3, 14322.00, 1, 3, 18.00, N'5.JPG'
),
(
    N'G432G6',
    N'Пуф трансформер кровать раскладушка светло-коричневый велюр',
    4,
    N'Пуф трансформер 5в1 представляет собой уникальное сочетание функций, выступая в качестве пуфика, столика, кресла, шезлонга и дополнительного спального места.',
    3, 4, 6149.00, 1, 3, 22.00, N'6.JPG'
),
(
    N'H542F5',
    N'Диван, Прямой диван, диван кровать, Рио симпл механизм Пантограф. Симпл-16',
    2,
    N'Диван Рио симпл от "Золотое Руно" - это сочетание комфорта, функциональности и стильного дизайна.',
    3, 3, 20708.00, 1, 5, 4.00, N'7.JPG'
),
(
    N'C346F5',
    N'Полка настенная ромб Лофт, черная, 40 см',
    5,
    N'Полочки для цветов в стиле лофт. Подойдут как для цветов, так и в качестве декоративного элемента. Полки подойдут для дома, офиса, кафе, ресторана.',
    4, 4, 2843.00, 1, 4, 5.00, N'8.JPG'
),
(
    N'F256G6',
    N'Стулья для кухни',
    6,
    N'Набор из четырех стульев в лофт-дизайне станет любимой мебелью для отдыха и подойдет для взрослых и детей.',
    4, 4, 4760.00, 1, 2, 6.00, N'9.JPG'
),
(
    N'J532V5',
    N'Магнитная полка, для холодильника, металл, 3шт, универсальная, чёрная',
    5,
    N'Магнитная полка для холодильника - это удобный и практичный аксессуар, который поможет организовать пространство в вашем доме.',
    4, 4, 1387.00, 1, 6, 8.00, N'10.JPG'
);
GO

-- ------------------------------------------------------------
-- Заказы и позиции заказов
-- ClientId: Степанов=7, Михайлюк=8, Ситдикова=9, Ворсин=10
-- StatusId: 1=Новый, 2=Завершен
-- ------------------------------------------------------------

DECLARE @OrderId INT;

-- Заказ 1: 2024-02-27, доставка 2024-04-20, ПВ=1, Степанов, Новый
INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, StatusId, ReceiptCode)
VALUES ('2024-02-27', '2024-04-20', 1, 7, 1, N'901');
SET @OrderId = SCOPE_IDENTITY();
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'А112Т4', 2);
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'G843H5', 2);

-- Заказ 2: 2024-09-28, доставка 2024-04-21, ПВ=11, Михайлюк, Новый
INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, StatusId, ReceiptCode)
VALUES ('2024-09-28', '2024-04-21', 11, 8, 1, N'902');
SET @OrderId = SCOPE_IDENTITY();
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'G843H5', 1);
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'А112Т4', 1);

-- Заказ 3: 2024-03-21, доставка 2024-04-22, ПВ=2, Ситдикова, Новый
INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, StatusId, ReceiptCode)
VALUES ('2024-03-21', '2024-04-22', 2, 9, 1, N'903');
SET @OrderId = SCOPE_IDENTITY();
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'D325D4', 10);
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'S432T5', 10);

-- Заказ 4: 2024-02-20, доставка 2024-04-23, ПВ=11, Ворсин, Завершен
INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, StatusId, ReceiptCode)
VALUES ('2024-02-20', '2024-04-23', 11, 10, 2, N'904');
SET @OrderId = SCOPE_IDENTITY();
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'F325D4', 5);
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'D325D4', 4);

-- Заказ 5: 2024-03-17, доставка 2024-04-24, ПВ=2, Степанов, Завершен
INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, StatusId, ReceiptCode)
VALUES ('2024-03-17', '2024-04-24', 2, 7, 2, N'905');
SET @OrderId = SCOPE_IDENTITY();
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'G432G6', 20);
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'H542F5', 20);

-- Заказ 6: 2024-03-01, доставка 2024-04-25, ПВ=15, Михайлюк, Завершен
INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, StatusId, ReceiptCode)
VALUES ('2024-03-01', '2024-04-25', 15, 8, 2, N'906');
SET @OrderId = SCOPE_IDENTITY();
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'А112Т4', 2);
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'G843H5', 2);

-- Заказ 7: дата заказа 30.02.2024 — некорректная (февраль не имеет 30 дней) → NULL
-- Доставка 2024-04-26, ПВ=3, Ситдикова, Завершен
INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, StatusId, ReceiptCode)
VALUES (NULL, '2024-04-26', 3, 9, 2, N'907');
SET @OrderId = SCOPE_IDENTITY();
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'G843H5', 1);
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'А112Т4', 1);

-- Заказ 8: 2024-03-31, доставка 2024-04-27, ПВ=19, Ворсин, Новый
INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, StatusId, ReceiptCode)
VALUES ('2024-03-31', '2024-04-27', 19, 10, 1, N'908');
SET @OrderId = SCOPE_IDENTITY();
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'D325D4', 10);
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'S432T5', 10);

-- Заказ 9: 2024-04-02, доставка 2024-04-28, ПВ=5, Ситдикова, Новый
INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, StatusId, ReceiptCode)
VALUES ('2024-04-02', '2024-04-28', 5, 9, 1, N'909');
SET @OrderId = SCOPE_IDENTITY();
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'F325D4', 5);
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'D325D4', 4);

-- Заказ 10: 2024-04-03, доставка 2024-04-29, ПВ=19, Ворсин, Новый
INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, StatusId, ReceiptCode)
VALUES ('2024-04-03', '2024-04-29', 19, 10, 1, N'910');
SET @OrderId = SCOPE_IDENTITY();
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'G432G6', 20);
INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) VALUES (@OrderId, N'H542F5', 20);
GO

PRINT N'База данных MebelOrgDB успешно заполнена данными.';
GO
