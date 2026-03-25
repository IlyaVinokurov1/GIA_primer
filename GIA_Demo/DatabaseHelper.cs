using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace GIA_BU_Demo
{
    public class DatabaseHelper
    {
        private string connectionString = @"Data Source=DESKTOP-EBMNJB3\SQLEXPRESS;Initial Catalog=ShoeStore1;Integrated Security=True";

        // ========== АВТОРИЗАЦИЯ ==========
        public DataTable Login(string login, string password)
        {
            string query = @"
                SELECT u.Id, u.Login, u.FullName, r.Name as Role
                FROM Users u
                JOIN Roles r ON u.RoleId = r.Id
                WHERE u.Login = @login AND u.Password = @password";

            return ExecuteQuery(query,
                new SqlParameter("@login", login),
                new SqlParameter("@password", password));
        }

        // ========== ТОВАРЫ (базовый) ==========
        public DataTable GetProducts()
        {
            string query = @"
                SELECT p.Id, p.Name, c.Name as Category, m.Name as Manufacturer,
                       p.Description, p.Price, p.Discount, p.Quantity,
                       p.CategoryId, p.ManufacturerId
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryId = c.Id
                LEFT JOIN Manufacturers m ON p.ManufacturerId = m.Id
                ORDER BY p.Name";
            return ExecuteQuery(query);
        }

        // ========== ТОВАРЫ (с фильтрацией) ==========
        public DataTable GetProductsFiltered(string search, int? categoryId, string sort)
        {
            string query = @"
                SELECT p.Id, p.Name, c.Name as Category, m.Name as Manufacturer,
                       p.Description, p.Price, p.Discount, p.Quantity,
                       p.CategoryId, p.ManufacturerId
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryId = c.Id
                LEFT JOIN Manufacturers m ON p.ManufacturerId = m.Id
                WHERE (@search = '' OR p.Name LIKE '%' + @search + '%' OR p.Description LIKE '%' + @search + '%')
                  AND (@categoryId IS NULL OR p.CategoryId = @categoryId)
                ORDER BY CASE WHEN @sort = 'ASC' THEN p.Quantity END ASC,
                         CASE WHEN @sort = 'DESC' THEN p.Quantity END DESC,
                         p.Name";

            return ExecuteQuery(query,
                new SqlParameter("@search", search ?? ""),
                new SqlParameter("@categoryId", (object)categoryId ?? DBNull.Value),
                new SqlParameter("@sort", sort ?? ""));
        }

        // ========== ТОВАР ПО ID ==========
        public DataTable GetProductById(int id)
        {
            string query = "SELECT * FROM Products WHERE Id = @id";
            return ExecuteQuery(query, new SqlParameter("@id", id));
        }

        // ========== ДОБАВИТЬ ТОВАР ==========
        public int AddProduct(string name, int categoryId, int manufacturerId, string description,
                              decimal price, decimal discount, int quantity)
        {
            string query = @"
                INSERT INTO Products (Name, CategoryId, ManufacturerId, Description, Price, Discount, Quantity)
                VALUES (@name, @categoryId, @manufacturerId, @desc, @price, @discount, @quantity);
                SELECT SCOPE_IDENTITY();";

            return Convert.ToInt32(ExecuteScalar(query,
                new SqlParameter("@name", name),
                new SqlParameter("@categoryId", categoryId),
                new SqlParameter("@manufacturerId", manufacturerId),
                new SqlParameter("@desc", description ?? ""),
                new SqlParameter("@price", price),
                new SqlParameter("@discount", discount),
                new SqlParameter("@quantity", quantity)));
        }

        // ========== ОБНОВИТЬ ТОВАР ==========
        public void UpdateProduct(int id, string name, int categoryId, int manufacturerId, string description,
                                  decimal price, decimal discount, int quantity)
        {
            string query = @"
                UPDATE Products 
                SET Name = @name, CategoryId = @categoryId, ManufacturerId = @manufacturerId,
                    Description = @desc, Price = @price, Discount = @discount, Quantity = @quantity
                WHERE Id = @id";

            ExecuteNonQuery(query,
                new SqlParameter("@id", id),
                new SqlParameter("@name", name),
                new SqlParameter("@categoryId", categoryId),
                new SqlParameter("@manufacturerId", manufacturerId),
                new SqlParameter("@desc", description ?? ""),
                new SqlParameter("@price", price),
                new SqlParameter("@discount", discount),
                new SqlParameter("@quantity", quantity));
        }

        // ========== УДАЛИТЬ ТОВАР ==========
        public void DeleteProduct(int id)
        {
            string query = "DELETE FROM Products WHERE Id = @id";
            ExecuteNonQuery(query, new SqlParameter("@id", id));
        }

        // ========== КАТЕГОРИИ ==========
        public DataTable GetCategories()
        {
            return ExecuteQuery("SELECT Id, Name FROM Categories ORDER BY Name");
        }

        // ========== ПРОИЗВОДИТЕЛИ ==========
        public DataTable GetManufacturers()
        {
            return ExecuteQuery("SELECT Id, Name FROM Manufacturers ORDER BY Name");
        }

        // ========== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ==========
        private DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        private object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }

        private void ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}