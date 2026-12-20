using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using MebelOrg.Models;

namespace MebelOrg.Data
{
    /// <summary>
    /// Слой доступа к данным: авторизация, чтение справочников и CRUD-операции
    /// над товарами и заказами. Все обращения к БД сосредоточены в этом классе.
    /// </summary>
    public static class DatabaseHelper
    {
        private static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["MebelOrgDB"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    throw new InvalidOperationException(
                        "В файле App.config не задана строка подключения 'MebelOrgDB'.");
                }

                return setting.ConnectionString;
            }
        }

        private static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>
        /// Проверяет доступность подключения к базе данных.
        /// </summary>
        public static void TestConnection()
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
            }
        }

        // ----------------------------------------------------------------
        // Авторизация
        // ----------------------------------------------------------------

        /// <summary>
        /// Возвращает пользователя по логину и паролю либо null, если пара
        /// логин/пароль не найдена.
        /// </summary>
        public static User Authenticate(string login, string password)
        {
            const string sql =
                "SELECT u.UserId, u.RoleId, r.RoleName, u.FullName, u.Login " +
                "FROM Users u " +
                "INNER JOIN Roles r ON r.RoleId = u.RoleId " +
                "WHERE u.Login = @Login AND u.Password = @Password";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Login", login);
                command.Parameters.AddWithValue("@Password", password);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new User
                    {
                        UserId = reader.GetInt32(0),
                        RoleId = reader.GetInt32(1),
                        RoleName = reader.GetString(2),
                        FullName = reader.GetString(3),
                        Login = reader.GetString(4)
                    };
                }
            }
        }

        // ----------------------------------------------------------------
        // Товары
        // ----------------------------------------------------------------

        public static List<Product> GetProducts()
        {
            const string sql =
                "SELECT p.Article, p.ProductName, p.CategoryId, c.CategoryName, p.Description, " +
                "       p.ManufacturerId, m.ManufacturerName, p.SupplierId, s.SupplierName, " +
                "       p.Price, p.UnitId, u.UnitName, p.StockQuantity, p.Discount, p.ImagePath " +
                "FROM Products p " +
                "INNER JOIN Categories c    ON c.CategoryId = p.CategoryId " +
                "INNER JOIN Manufacturers m ON m.ManufacturerId = p.ManufacturerId " +
                "INNER JOIN Suppliers s     ON s.SupplierId = p.SupplierId " +
                "INNER JOIN Units u         ON u.UnitId = p.UnitId " +
                "ORDER BY p.ProductName";

            var products = new List<Product>();

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            Article = reader.GetString(0),
                            ProductName = reader.GetString(1),
                            CategoryId = reader.GetInt32(2),
                            CategoryName = reader.GetString(3),
                            Description = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                            ManufacturerId = reader.GetInt32(5),
                            ManufacturerName = reader.GetString(6),
                            SupplierId = reader.GetInt32(7),
                            SupplierName = reader.GetString(8),
                            Price = reader.GetDecimal(9),
                            UnitId = reader.GetInt32(10),
                            UnitName = reader.GetString(11),
                            StockQuantity = reader.GetInt32(12),
                            Discount = reader.GetDecimal(13),
                            ImagePath = reader.IsDBNull(14) ? null : reader.GetString(14)
                        });
                    }
                }
            }

            return products;
        }

        public static bool ArticleExists(string article)
        {
            const string sql = "SELECT COUNT(*) FROM Products WHERE Article = @Article";
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Article", article);
                connection.Open();
                return (int)command.ExecuteScalar() > 0;
            }
        }

        public static void AddProduct(Product product)
        {
            const string sql =
                "INSERT INTO Products (Article, ProductName, CategoryId, Description, ManufacturerId, " +
                "SupplierId, Price, UnitId, StockQuantity, Discount, ImagePath) " +
                "VALUES (@Article, @ProductName, @CategoryId, @Description, @ManufacturerId, " +
                "@SupplierId, @Price, @UnitId, @StockQuantity, @Discount, @ImagePath)";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                FillProductParameters(command, product);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static void UpdateProduct(Product product)
        {
            const string sql =
                "UPDATE Products SET ProductName = @ProductName, CategoryId = @CategoryId, " +
                "Description = @Description, ManufacturerId = @ManufacturerId, SupplierId = @SupplierId, " +
                "Price = @Price, UnitId = @UnitId, StockQuantity = @StockQuantity, Discount = @Discount, " +
                "ImagePath = @ImagePath WHERE Article = @Article";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                FillProductParameters(command, product);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static void FillProductParameters(SqlCommand command, Product product)
        {
            command.Parameters.AddWithValue("@Article", product.Article);
            command.Parameters.AddWithValue("@ProductName", product.ProductName);
            command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
            command.Parameters.AddWithValue("@Description",
                (object)product.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@ManufacturerId", product.ManufacturerId);
            command.Parameters.AddWithValue("@SupplierId", product.SupplierId);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@UnitId", product.UnitId);
            command.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);
            command.Parameters.AddWithValue("@Discount", product.Discount);
            command.Parameters.AddWithValue("@ImagePath",
                (object)product.ImagePath ?? DBNull.Value);
        }

        /// <summary>
        /// Возвращает количество позиций заказов, в которых используется товар.
        /// Используется, чтобы запретить удаление товара, присутствующего в заказе.
        /// </summary>
        public static int CountProductUsageInOrders(string article)
        {
            const string sql =
                "SELECT COUNT(*) FROM OrderItems WHERE ProductArticle = @Article";
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Article", article);
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        public static void DeleteProduct(string article)
        {
            const string sql = "DELETE FROM Products WHERE Article = @Article";
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Article", article);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // ----------------------------------------------------------------
        // Справочники
        // ----------------------------------------------------------------

        public static Dictionary<int, string> GetCategories()
        {
            return GetLookup("SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName");
        }

        public static Dictionary<int, string> GetManufacturers()
        {
            return GetLookup("SELECT ManufacturerId, ManufacturerName FROM Manufacturers ORDER BY ManufacturerName");
        }

        public static Dictionary<int, string> GetSuppliers()
        {
            return GetLookup("SELECT SupplierId, SupplierName FROM Suppliers ORDER BY SupplierName");
        }

        public static Dictionary<int, string> GetUnits()
        {
            return GetLookup("SELECT UnitId, UnitName FROM Units ORDER BY UnitName");
        }

        public static Dictionary<int, string> GetOrderStatuses()
        {
            return GetLookup("SELECT StatusId, StatusName FROM OrderStatuses ORDER BY StatusName");
        }

        public static Dictionary<int, string> GetPickupPoints()
        {
            return GetLookup("SELECT PickupPointId, Address FROM PickupPoints ORDER BY Address");
        }

        public static Dictionary<int, string> GetClients()
        {
            return GetLookup(
                "SELECT UserId, FullName FROM Users WHERE RoleId = 3 ORDER BY FullName");
        }

        /// <summary>
        /// Список артикулов товаров с подписью "артикул — наименование"
        /// для выбора товара в заказе.
        /// </summary>
        public static List<KeyValuePair<string, string>> GetProductArticles()
        {
            const string sql =
                "SELECT Article, ProductName FROM Products ORDER BY ProductName";
            var result = new List<KeyValuePair<string, string>>();

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string article = reader.GetString(0);
                        string name = reader.GetString(1);
                        result.Add(new KeyValuePair<string, string>(
                            article, article + " — " + name));
                    }
                }
            }

            return result;
        }

        private static Dictionary<int, string> GetLookup(string sql)
        {
            var result = new Dictionary<int, string>();
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result[reader.GetInt32(0)] = reader.GetString(1);
                    }
                }
            }

            return result;
        }

        // ----------------------------------------------------------------
        // Заказы
        // ----------------------------------------------------------------

        public static List<Order> GetOrders()
        {
            const string sql =
                "SELECT o.OrderId, o.OrderDate, o.DeliveryDate, o.PickupPointId, pp.Address, " +
                "       o.ClientId, cu.FullName, o.StatusId, st.StatusName, o.ReceiptCode " +
                "FROM Orders o " +
                "INNER JOIN PickupPoints pp  ON pp.PickupPointId = o.PickupPointId " +
                "INNER JOIN Users cu         ON cu.UserId = o.ClientId " +
                "INNER JOIN OrderStatuses st ON st.StatusId = o.StatusId " +
                "ORDER BY o.OrderId";

            var orders = new List<Order>();

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            OrderId = reader.GetInt32(0),
                            OrderDate = reader.IsDBNull(1) ? (DateTime?)null : reader.GetDateTime(1),
                            DeliveryDate = reader.IsDBNull(2) ? (DateTime?)null : reader.GetDateTime(2),
                            PickupPointId = reader.GetInt32(3),
                            PickupPointAddress = reader.GetString(4),
                            ClientId = reader.GetInt32(5),
                            ClientName = reader.GetString(6),
                            StatusId = reader.GetInt32(7),
                            StatusName = reader.GetString(8),
                            ReceiptCode = reader.IsDBNull(9) ? null : reader.GetString(9)
                        });
                    }
                }
            }

            return orders;
        }

        public static int AddOrder(Order order)
        {
            const string sql =
                "INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, StatusId, ReceiptCode) " +
                "VALUES (@OrderDate, @DeliveryDate, @PickupPointId, @ClientId, @StatusId, @ReceiptCode); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                FillOrderParameters(command, order);
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        public static void UpdateOrder(Order order)
        {
            const string sql =
                "UPDATE Orders SET OrderDate = @OrderDate, DeliveryDate = @DeliveryDate, " +
                "PickupPointId = @PickupPointId, ClientId = @ClientId, StatusId = @StatusId, " +
                "ReceiptCode = @ReceiptCode WHERE OrderId = @OrderId";

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                FillOrderParameters(command, order);
                command.Parameters.AddWithValue("@OrderId", order.OrderId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static void FillOrderParameters(SqlCommand command, Order order)
        {
            command.Parameters.AddWithValue("@OrderDate",
                (object)order.OrderDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@DeliveryDate",
                (object)order.DeliveryDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@PickupPointId", order.PickupPointId);
            command.Parameters.AddWithValue("@ClientId", order.ClientId);
            command.Parameters.AddWithValue("@StatusId", order.StatusId);
            command.Parameters.AddWithValue("@ReceiptCode",
                (object)order.ReceiptCode ?? DBNull.Value);
        }

        public static void DeleteOrder(int orderId)
        {
            // Позиции заказа удаляются каскадно (ON DELETE CASCADE).
            const string sql = "DELETE FROM Orders WHERE OrderId = @OrderId";
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Атомарно сохраняет заказ и его основную позицию в рамках одной транзакции,
        /// чтобы при ошибке записи позиции не оставался пустой заказ.
        /// </summary>
        public static int SaveOrderWithItem(
            Order order,
            bool isEdit,
            int existingOrderItemId,
            string productArticle,
            int quantity)
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    int orderId;
                    if (isEdit)
                    {
                        const string updateOrderSql =
                            "UPDATE Orders SET OrderDate = @OrderDate, DeliveryDate = @DeliveryDate, " +
                            "PickupPointId = @PickupPointId, ClientId = @ClientId, StatusId = @StatusId, " +
                            "ReceiptCode = @ReceiptCode WHERE OrderId = @OrderId";

                        using (var command = new SqlCommand(updateOrderSql, connection, transaction))
                        {
                            FillOrderParameters(command, order);
                            command.Parameters.AddWithValue("@OrderId", order.OrderId);
                            command.ExecuteNonQuery();
                        }

                        orderId = order.OrderId;

                        if (existingOrderItemId > 0)
                        {
                            const string updateItemSql =
                                "UPDATE OrderItems SET ProductArticle = @ProductArticle, Quantity = @Quantity " +
                                "WHERE OrderItemId = @OrderItemId";

                            using (var command = new SqlCommand(updateItemSql, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@OrderItemId", existingOrderItemId);
                                command.Parameters.AddWithValue("@ProductArticle", productArticle);
                                command.Parameters.AddWithValue("@Quantity", quantity);
                                command.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            InsertOrderItem(connection, transaction, orderId, productArticle, quantity);
                        }
                    }
                    else
                    {
                        const string insertOrderSql =
                            "INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientId, StatusId, ReceiptCode) " +
                            "VALUES (@OrderDate, @DeliveryDate, @PickupPointId, @ClientId, @StatusId, @ReceiptCode); " +
                            "SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (var command = new SqlCommand(insertOrderSql, connection, transaction))
                        {
                            FillOrderParameters(command, order);
                            orderId = (int)command.ExecuteScalar();
                        }

                        InsertOrderItem(connection, transaction, orderId, productArticle, quantity);
                    }

                    transaction.Commit();
                    return orderId;
                }
            }
        }

        private static void InsertOrderItem(
            SqlConnection connection,
            SqlTransaction transaction,
            int orderId,
            string productArticle,
            int quantity)
        {
            const string sql =
                "INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) " +
                "VALUES (@OrderId, @ProductArticle, @Quantity)";

            using (var command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);
                command.Parameters.AddWithValue("@ProductArticle", productArticle);
                command.Parameters.AddWithValue("@Quantity", quantity);
                command.ExecuteNonQuery();
            }
        }

        // ----------------------------------------------------------------
        // Позиции заказа
        // ----------------------------------------------------------------

        public static List<OrderItem> GetOrderItems(int orderId)
        {
            const string sql =
                "SELECT oi.OrderItemId, oi.OrderId, oi.ProductArticle, p.ProductName, oi.Quantity " +
                "FROM OrderItems oi " +
                "INNER JOIN Products p ON p.Article = oi.ProductArticle " +
                "WHERE oi.OrderId = @OrderId " +
                "ORDER BY oi.OrderItemId";

            var items = new List<OrderItem>();

            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new OrderItem
                        {
                            OrderItemId = reader.GetInt32(0),
                            OrderId = reader.GetInt32(1),
                            ProductArticle = reader.GetString(2),
                            ProductName = reader.GetString(3),
                            Quantity = reader.GetInt32(4)
                        });
                    }
                }
            }

            return items;
        }

        public static void AddOrderItem(int orderId, string productArticle, int quantity)
        {
            const string sql =
                "INSERT INTO OrderItems (OrderId, ProductArticle, Quantity) " +
                "VALUES (@OrderId, @ProductArticle, @Quantity)";
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);
                command.Parameters.AddWithValue("@ProductArticle", productArticle);
                command.Parameters.AddWithValue("@Quantity", quantity);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static void UpdateOrderItem(int orderItemId, string productArticle, int quantity)
        {
            const string sql =
                "UPDATE OrderItems SET ProductArticle = @ProductArticle, Quantity = @Quantity " +
                "WHERE OrderItemId = @OrderItemId";
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@OrderItemId", orderItemId);
                command.Parameters.AddWithValue("@ProductArticle", productArticle);
                command.Parameters.AddWithValue("@Quantity", quantity);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
