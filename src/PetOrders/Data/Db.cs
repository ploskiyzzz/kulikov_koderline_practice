
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace PetOrders
{
    public static class Db
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["PetOrdersConnection"].ConnectionString;

        public static void TestConnection()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
                connection.Open();
        }

        public static DataTable GetCategories()
        {
            string sql = @"
SELECT 0 AS Id, N'Все категории' AS Name
UNION ALL
SELECT id, Name
FROM Categories
ORDER BY Id;";

            return Select(sql);
        }

        public static DataTable GetProducts(string search, int categoryId, int sortOrder)
        {
            string sql = @"
WITH ProductStocks AS
(
    SELECT idProduct, SUM(Quantity) AS TotalQuantity
    FROM ProductItems
    GROUP BY idProduct
),
OrderedProducts AS
(
    SELECT DISTINCT pi.idProduct
    FROM Orders o
    JOIN OrderItems oi ON oi.idOrder = o.id
    JOIN ProductItems pi ON pi.id = oi.idProductItem
    WHERE o.OrderDate >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) - 1, 0)
      AND o.OrderDate < DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)
)
SELECT
    p.id AS Id,
    p.Name,
    c.Name AS Category,
    p.Manufacturer,
    p.Composition,
    p.Description,
    p.Price,
    p.ImagePath,
    ISNULL(ps.TotalQuantity, 0) AS TotalQuantity,
    CASE WHEN op.idProduct IS NULL THEN 0 ELSE 1 END AS HasOrdersLastMonth
FROM Products p
JOIN Subcategories sc ON sc.id = p.idSubcategory
JOIN Categories c ON c.id = sc.idCategory
LEFT JOIN ProductStocks ps ON ps.idProduct = p.id
LEFT JOIN OrderedProducts op ON op.idProduct = p.id
WHERE
    (@CategoryId = 0 OR c.id = @CategoryId)
    AND
    (@SearchPattern = N'%%'
     OR p.Name LIKE @SearchPattern
     OR p.Description LIKE @SearchPattern)
ORDER BY p.Name;";

            DataTable table = Select(sql, new SqlParameter("@CategoryId", SqlDbType.Int) { Value = categoryId }, new SqlParameter("@SearchPattern", SqlDbType.NVarChar, 4000) { Value = "%" + (search ?? "").Trim() + "%" });

            PrepareProducts(table);

            if (sortOrder == 1)
                table.DefaultView.Sort = "PriceWithDiscount ASC";
            else if (sortOrder == 2)
                table.DefaultView.Sort = "PriceWithDiscount DESC";

            return table.DefaultView.ToTable();
        }

        public static DataTable GetProduct(int productId)
        {
            string sql = @"
SELECT
    p.id AS Id,
    p.Name,
    c.Name AS Category,
    p.Manufacturer,
    p.Composition,
    p.Description,
    p.Price,
    p.ImagePath,
    ISNULL(SUM(pi.Quantity), 0) AS TotalQuantity,
    CASE WHEN EXISTS
    (
        SELECT 1
        FROM Orders o
        JOIN OrderItems oi ON oi.idOrder = o.id
        JOIN ProductItems item ON item.id = oi.idProductItem
        WHERE item.idProduct = p.id
          AND o.OrderDate >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) - 1, 0)
          AND o.OrderDate < DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)
    ) THEN 1 ELSE 0 END AS HasOrdersLastMonth
FROM Products p
JOIN Subcategories sc ON sc.id = p.idSubcategory
JOIN Categories c ON c.id = sc.idCategory
LEFT JOIN ProductItems pi ON pi.idProduct = p.id
WHERE p.id = @ProductId
GROUP BY
    p.id, p.Name, c.Name, p.Manufacturer,
    p.Composition, p.Description, p.Price, p.ImagePath;";

            return Select(sql, new SqlParameter("@ProductId", SqlDbType.Int) { Value = productId });
        }

        public static DataTable GetProductItems(int productId)
        {
            string sql = @"
SELECT
    pi.id AS ProductItemId,
    s.SizeValue,
    pi.Quantity
FROM ProductItems pi
JOIN Sizes s ON s.id = pi.idSize
WHERE pi.idProduct = @ProductId
ORDER BY s.id;";

            return Select(sql, new SqlParameter("@ProductId", SqlDbType.Int) { Value = productId });
        }

        public static DataTable GetCustomers()
        {
            string sql = @"
SELECT
    id AS Id,
    Surname + N' ' + Name + N' ' + Otchestvo AS FullName
FROM Customers
ORDER BY Surname, Name;";

            return Select(sql);
        }

        public static DataTable GetOrders()
        {
            string sql = @"
SELECT
    o.id AS OrderId,
    o.OrderDate,
    c.Surname + N' ' + c.Name + N' ' + c.Otchestvo AS CustomerName
FROM Orders o
INNER JOIN Customers c ON c.id = o.idCustomer
ORDER BY o.OrderDate DESC, o.id DESC;";

            return Select(sql);
        }

        public static DataTable GetOrderInfo(int orderId)
        {
            string sql = @"
SELECT
    o.id AS OrderId,
    o.OrderDate,
    c.Surname + N' ' + c.Name + N' ' + c.Otchestvo AS CustomerName
FROM Orders o
INNER JOIN Customers c ON c.id = o.idCustomer
WHERE o.id = @OrderId;";

            return Select(sql, new SqlParameter("@OrderId", SqlDbType.Int) { Value = orderId });
        }

        public static DataTable GetOrderItems(int orderId)
        {
            string sql = @"
SELECT
    oi.id AS OrderItemId,
    pi.id AS ProductItemId,
    p.Name AS ProductName,
    p.Manufacturer,
    s.SizeValue,
    oi.Quantity,
    oi.UnitPrice,
    oi.Quantity * oi.UnitPrice AS LineTotal
FROM OrderItems oi
INNER JOIN ProductItems pi ON pi.id = oi.idProductItem
INNER JOIN Products p ON p.id = pi.idProduct
INNER JOIN Sizes s ON s.id = pi.idSize
WHERE oi.idOrder = @OrderId
ORDER BY p.Name, s.id;";

            return Select(sql, new SqlParameter("@OrderId", SqlDbType.Int) { Value = orderId });
        }

        public static void UpdateOrderDate(int orderId, DateTime orderDate)
        {
            string sql = @"
UPDATE Orders
SET OrderDate = @OrderDate
WHERE id = @OrderId;";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                command.Parameters.Add("@OrderDate", SqlDbType.Date).Value = orderDate.Date;

                connection.Open();

                if (command.ExecuteNonQuery() == 0)
                    throw new Exception("Заказ не найден.");
            }
        }

        public static void DeleteOrderItem(int orderItemId)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int productItemId;
                        int quantity;

                        string sql = @"
SELECT idProductItem, Quantity
FROM OrderItems WITH (UPDLOCK, ROWLOCK)
WHERE id = @OrderItemId;";

                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderItemId", SqlDbType.Int).Value = orderItemId;

                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception("Товарная позиция не найдена.");

                                productItemId = Convert.ToInt32(reader["idProductItem"]);
                                quantity = Convert.ToInt32(reader["Quantity"]);
                            }
                        }

                        sql = @"
UPDATE ProductItems
SET Quantity = Quantity + @Quantity
WHERE id = @ProductItemId;";

                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                            command.Parameters.Add("@ProductItemId", SqlDbType.Int).Value = productItemId;

                            if (command.ExecuteNonQuery() == 0)
                                throw new Exception("Не удалось восстановить остаток товара.");
                        }

                        sql = "DELETE FROM OrderItems WHERE id = @OrderItemId;";

                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderItemId", SqlDbType.Int).Value = orderItemId;

                            if (command.ExecuteNonQuery() == 0)
                                throw new Exception("Не удалось удалить товарную позицию.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public static void DeleteOrder(int orderId)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string sql = @"
SELECT id
FROM Orders WITH (UPDLOCK, ROWLOCK)
WHERE id = @OrderId;";

                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;

                            if (command.ExecuteScalar() == null)
                                throw new Exception("Заказ не найден.");
                        }

                        sql = @"
UPDATE pi
SET pi.Quantity = pi.Quantity + items.TotalQuantity
FROM ProductItems pi
INNER JOIN
(
    SELECT idProductItem, SUM(Quantity) AS TotalQuantity
    FROM OrderItems
    WHERE idOrder = @OrderId
    GROUP BY idProductItem
) items ON items.idProductItem = pi.id;";

                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                            command.ExecuteNonQuery();
                        }

                        sql = "DELETE FROM Orders WHERE id = @OrderId;";

                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;

                            if (command.ExecuteNonQuery() == 0)
                                throw new Exception("Не удалось удалить заказ.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public static UserInfo GetUserByLogin(string login)
        {
            string sql = @"
SELECT
    u.id AS Id,
    u.Surname + N' ' + u.Name + N' ' + u.Otchestvo AS Fio,
    r.Name AS Role
FROM AppUsers u
JOIN Roles r ON r.id = u.idRole
WHERE u.Login = @Login;";

            DataTable table = Select(sql, new SqlParameter("@Login", SqlDbType.NVarChar, 150) { Value = login.Trim() });

            if (table.Rows.Count == 0)
                return null;

            DataRow row = table.Rows[0];

            return new UserInfo
            {
                Id = Convert.ToInt32(row["Id"]),
                Fio = Convert.ToString(row["Fio"]),
                Role = Convert.ToString(row["Role"])
            };
        }

        private static void PrepareProducts(DataTable table)
        {
            table.Columns.Add("PriceWithDiscount", typeof(decimal));
            table.Columns.Add("StockText", typeof(string));

            foreach (DataRow row in table.Rows)
            {
                decimal price = Convert.ToDecimal(row["Price"]);
                int stock = Convert.ToInt32(row["TotalQuantity"]);
                bool hasOrders = Convert.ToInt32(row["HasOrdersLastMonth"]) == 1;

                row["PriceWithDiscount"] = Pricing.WithDiscount(price, hasOrders);
                row["StockText"] = stock > 5 ? "много" : "мало";
            }
        }

        public static int SaveOrder(int customerId, int userId, List<CartItem> items)
        {
            if (customerId <= 0 || userId <= 0 || items == null || items.Count == 0)
                throw new ArgumentException("Проверьте данные заказа.");

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string sql = @"
INSERT INTO Orders (idCustomer, idUser)
VALUES (@CustomerId, @UserId);
SELECT CAST(SCOPE_IDENTITY() AS int);";

                        int orderId;

                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                            command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                            orderId = Convert.ToInt32(command.ExecuteScalar());
                        }

                        foreach (CartItem item in items)
                        {
                            if (item == null || item.Quantity < 1 || item.ProductItemId <= 0 || item.Price < 0)
                                throw new ArgumentException("Некорректные данные товара.");

                            sql = @"
UPDATE ProductItems
SET Quantity = Quantity - @Quantity
WHERE id = @ProductItemId AND Quantity >= @Quantity;";

                            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                            {
                                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                                command.Parameters.Add("@ProductItemId", SqlDbType.Int).Value = item.ProductItemId;

                                if (command.ExecuteNonQuery() == 0)
                                    throw new Exception("Недостаточно товара на складе: " + item.ProductName);
                            }

                            sql = @"
INSERT INTO OrderItems (idOrder, idProductItem, Quantity, UnitPrice)
VALUES (@OrderId, @ProductItemId, @Quantity, @UnitPrice);";

                            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                            {
                                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                                command.Parameters.Add("@ProductItemId", SqlDbType.Int).Value = item.ProductItemId;
                                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;

                                SqlParameter price = command.Parameters.Add("@UnitPrice", SqlDbType.Decimal);
                                price.Precision = 18;
                                price.Scale = 2;
                                price.Value = item.Price;

                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return orderId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static DataTable Select(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }
    }
}


