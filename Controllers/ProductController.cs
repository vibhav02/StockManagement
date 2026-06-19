using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using StockManagement.Models;

namespace StockManagement.Controllers
{
    public class ProductController : Controller
    {
        private readonly string connectionString = "Data Source=stockmanagement.db";

        public IActionResult Index(string search)
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            List<Product> products = new List<Product>();

            using (SqliteConnection con = new SqliteConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Products";

                if (!string.IsNullOrEmpty(search))
                {
                    query += " WHERE Name LIKE @Search";
                }

                SqliteCommand cmd = new SqliteCommand(query, con);

                if (!string.IsNullOrEmpty(search))
                {
                    cmd.Parameters.AddWithValue("@Search", "%" + search + "%");
                }

                SqliteDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString() ?? "",
                        Category = reader["Category"].ToString() ?? "",
                        Price = Convert.ToDecimal(reader["Price"]),
                        Quantity = Convert.ToInt32(reader["Quantity"])
                    });
                }
            }

            ViewBag.TotalProducts = products.Count;
            ViewBag.TotalQuantity = products.Sum(x => x.Quantity);
            ViewBag.TotalValue = products.Sum(x => x.Quantity * x.Price);
            ViewBag.Search = search;

            return View(products);
        }

        public IActionResult Save()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Save(Product product)
        {
            if (ModelState.IsValid)
            {
                using (SqliteConnection con = new SqliteConnection(connectionString))
                {
                    con.Open();

                    string query =
                    @"INSERT INTO Products
                    (Name, Category, Price, Quantity)
                    VALUES
                    (@Name, @Category, @Price, @Quantity)";

                    SqliteCommand cmd = new SqliteCommand(query, con);

                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Category", product.Category);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@Quantity", product.Quantity);

                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            using (SqliteConnection con = new SqliteConnection(connectionString))
            {
                con.Open();

                string query = "DELETE FROM Products WHERE Id=@Id";

                SqliteCommand cmd = new SqliteCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Product product = new Product();

            using (SqliteConnection con = new SqliteConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Products WHERE Id=@Id";

                SqliteCommand cmd = new SqliteCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", id);

                SqliteDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    product.Id = Convert.ToInt32(reader["Id"]);
                    product.Name = reader["Name"].ToString() ?? "";
                    product.Category = reader["Category"].ToString() ?? "";
                    product.Price = Convert.ToDecimal(reader["Price"]);
                    product.Quantity = Convert.ToInt32(reader["Quantity"]);
                }
            }

            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                using (SqliteConnection con = new SqliteConnection(connectionString))
                {
                    con.Open();

                    string query =
                    @"UPDATE Products
                      SET Name=@Name,
                          Category=@Category,
                          Price=@Price,
                          Quantity=@Quantity
                      WHERE Id=@Id";

                    SqliteCommand cmd = new SqliteCommand(query, con);

                    cmd.Parameters.AddWithValue("@Id", product.Id);
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Category", product.Category);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@Quantity", product.Quantity);

                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Index");
        }
    }
}