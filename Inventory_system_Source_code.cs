using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace InventoryManagementSystemSQL
{
    // Product class
    class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        
        public void DisplayInfo()
        {
            Console.WriteLine($"ID: {ProductId} | Name: {ProductName} | Qty: {Quantity} | Price: ${Price:F2} | Category: {Category}");
        }
    }
    
    // Transaction class
    class Transaction
    {
        public int TransactionId { get; set; }
        public int ProductId { get; set; }
        public string TransactionType { get; set; }
        public int Quantity { get; set; }
        public DateTime TransactionDate { get; set; }
        
        public void DisplayInfo()
        {
            Console.WriteLine($"TID: {TransactionId} | Product ID: {ProductId} | Type: {TransactionType} | Qty: {Quantity} | Date: {TransactionDate:yyyy-MM-dd HH:mm}");
        }
    }
    
    // Database Manager class
    class DatabaseManager
    {
        private string connectionString = "Data Source=inventory.db";
        
        // Constructor - initialize database
        public DatabaseManager()
        {
            InitializeDatabase();
        }
        
        // Create tables if they don't exist
        private void InitializeDatabase()
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    // Create Products table
                    string createProductsTable = @"
                        CREATE TABLE IF NOT EXISTS Products (
                            ProductId INTEGER PRIMARY KEY AUTOINCREMENT,
                            ProductName TEXT NOT NULL,
                            Quantity INTEGER NOT NULL DEFAULT 0,
                            Price REAL NOT NULL,
                            Category TEXT
                        )";
                    
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = createProductsTable;
                        command.ExecuteNonQuery();
                    }
                    
                    // Create Transactions table
                    string createTransactionsTable = @"
                        CREATE TABLE IF NOT EXISTS Transactions (
                            TransactionId INTEGER PRIMARY KEY AUTOINCREMENT,
                            ProductId INTEGER NOT NULL,
                            TransactionType TEXT NOT NULL,
                            Quantity INTEGER NOT NULL,
                            TransactionDate TEXT DEFAULT (datetime('now')),
                            FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
                        )";
                    
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = createTransactionsTable;
                        command.ExecuteNonQuery();
                    }
                    
                    Console.WriteLine("✓ Database initialized successfully!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database initialization error: {ex.Message}");
            }
        }
        
        // Add new product
        public void AddProduct(string name, int quantity, decimal price, string category)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "INSERT INTO Products (ProductName, Quantity, Price, Category) VALUES ($name, $quantity, $price, $category)";
                        command.Parameters.AddWithValue("$name", name);
                        command.Parameters.AddWithValue("$quantity", quantity);
                        command.Parameters.AddWithValue("$price", price);
                        command.Parameters.AddWithValue("$category", category);
                        
                        command.ExecuteNonQuery();
                        Console.WriteLine("\n✓ Product added successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding product: {ex.Message}");
            }
        }
        
        // Get all products
        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();
            
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "SELECT * FROM Products ORDER BY ProductId";
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Product product = new Product
                                {
                                    ProductId = reader.GetInt32(0),
                                    ProductName = reader.GetString(1),
                                    Quantity = reader.GetInt32(2),
                                    Price = (decimal)reader.GetDouble(3),
                                    Category = reader.IsDBNull(4) ? "" : reader.GetString(4)
                                };
                                products.Add(product);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving products: {ex.Message}");
            }
            
            return products;
        }
        
        // Get product by ID
        public Product GetProductById(int id)
        {
            Product product = null;
            
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "SELECT * FROM Products WHERE ProductId = $id";
                        command.Parameters.AddWithValue("$id", id);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                product = new Product
                                {
                                    ProductId = reader.GetInt32(0),
                                    ProductName = reader.GetString(1),
                                    Quantity = reader.GetInt32(2),
                                    Price = (decimal)reader.GetDouble(3),
                                    Category = reader.IsDBNull(4) ? "" : reader.GetString(4)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving product: {ex.Message}");
            }
            
            return product;
        }
        
        // Update product
        public void UpdateProduct(int id, string name, decimal price, string category)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "UPDATE Products SET ProductName = $name, Price = $price, Category = $category WHERE ProductId = $id";
                        command.Parameters.AddWithValue("$id", id);
                        command.Parameters.AddWithValue("$name", name);
                        command.Parameters.AddWithValue("$price", price);
                        command.Parameters.AddWithValue("$category", category);
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        
                        if (rowsAffected > 0)
                            Console.WriteLine("\n✓ Product updated successfully!");
                        else
                            Console.WriteLine("\n✗ Product not found!");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating product: {ex.Message}");
            }
        }
        
        // Delete product
        public void DeleteProduct(int id)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    // First delete related transactions
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "DELETE FROM Transactions WHERE ProductId = $id";
                        command.Parameters.AddWithValue("$id", id);
                        command.ExecuteNonQuery();
                    }
                    
                    // Then delete the product
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "DELETE FROM Products WHERE ProductId = $id";
                        command.Parameters.AddWithValue("$id", id);
                        int rowsAffected = command.ExecuteNonQuery();
                        
                        if (rowsAffected > 0)
                            Console.WriteLine("\n✓ Product deleted successfully!");
                        else
                            Console.WriteLine("\n✗ Product not found!");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting product: {ex.Message}");
            }
        }
        
        // Stock In operation
        public void StockIn(int productId, int quantity)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    // Update product quantity
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "UPDATE Products SET Quantity = Quantity + $quantity WHERE ProductId = $id";
                        command.Parameters.AddWithValue("$quantity", quantity);
                        command.Parameters.AddWithValue("$id", productId);
                        command.ExecuteNonQuery();
                    }
                    
                    // Record transaction
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "INSERT INTO Transactions (ProductId, TransactionType, Quantity) VALUES ($id, 'IN', $quantity)";
                        command.Parameters.AddWithValue("$id", productId);
                        command.Parameters.AddWithValue("$quantity", quantity);
                        command.ExecuteNonQuery();
                    }
                    
                    Console.WriteLine("\n✓ Stock added successfully!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in stock in: {ex.Message}");
            }
        }
        
        // Stock Out operation
        public bool StockOut(int productId, int quantity)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    // Check current quantity
                    int currentQuantity = 0;
                    
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "SELECT Quantity FROM Products WHERE ProductId = $id";
                        command.Parameters.AddWithValue("$id", productId);
                        object result = command.ExecuteScalar();
                        if (result != null)
                            currentQuantity = Convert.ToInt32(result);
                    }
                    
                    // CRITICAL VALIDATION: Prevent negative stock
                    if (quantity > currentQuantity)
                    {
                        Console.WriteLine($"\n✗ Error: Insufficient stock! Available: {currentQuantity}, Requested: {quantity}");
                        return false;
                    }
                    
                    // Update product quantity
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "UPDATE Products SET Quantity = Quantity - $quantity WHERE ProductId = $id";
                        command.Parameters.AddWithValue("$quantity", quantity);
                        command.Parameters.AddWithValue("$id", productId);
                        command.ExecuteNonQuery();
                    }
                    
                    // Record transaction
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "INSERT INTO Transactions (ProductId, TransactionType, Quantity) VALUES ($id, 'OUT', $quantity)";
                        command.Parameters.AddWithValue("$id", productId);
                        command.Parameters.AddWithValue("$quantity", quantity);
                        command.ExecuteNonQuery();
                    }
                    
                    Console.WriteLine("\n✓ Stock removed successfully!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in stock out: {ex.Message}");
                return false;
            }
        }
        
        // Get all transactions
        public List<Transaction> GetAllTransactions()
        {
            List<Transaction> transactions = new List<Transaction>();
            
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "SELECT * FROM Transactions ORDER BY TransactionDate DESC";
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Transaction transaction = new Transaction
                                {
                                    TransactionId = reader.GetInt32(0),
                                    ProductId = reader.GetInt32(1),
                                    TransactionType = reader.GetString(2),
                                    Quantity = reader.GetInt32(3),
                                    TransactionDate = DateTime.Parse(reader.GetString(4))
                                };
                                transactions.Add(transaction);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving transactions: {ex.Message}");
            }
            
            return transactions;
        }
        
        // Low stock report
        public List<Product> GetLowStockProducts(int threshold)
        {
            List<Product> products = new List<Product>();
            
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "SELECT * FROM Products WHERE Quantity <= $threshold ORDER BY Quantity";
                        command.Parameters.AddWithValue("$threshold", threshold);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Product product = new Product
                                {
                                    ProductId = reader.GetInt32(0),
                                    ProductName = reader.GetString(1),
                                    Quantity = reader.GetInt32(2),
                                    Price = (decimal)reader.GetDouble(3),
                                    Category = reader.IsDBNull(4) ? "" : reader.GetString(4)
                                };
                                products.Add(product);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting low stock products: {ex.Message}");
            }
            
            return products;
        }
        
        // Get inventory value
        public decimal GetInventoryValue()
        {
            decimal totalValue = 0;
            
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "SELECT SUM(Quantity * Price) FROM Products";
                        
                        object result = command.ExecuteScalar();
                        if (result != DBNull.Value && result != null)
                            totalValue = Convert.ToDecimal(result);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error calculating inventory value: {ex.Message}");
            }
            
            return totalValue;
        }
    }
    
    // Main Program
    class Program
    {
        static DatabaseManager db = new DatabaseManager();
        
        static void Main(string[] args)
        {
            bool running = true;
            
            Console.WriteLine("╔════════════════════════════════════════════╗");
            Console.WriteLine("║        INVENTORY MANAGEMENT SYSTEM         ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
            
            while (running)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════╗");
                Console.WriteLine("║              MAIN MENU                     ║");
                Console.WriteLine("╠════════════════════════════════════════════╣");
                Console.WriteLine("║  1. Add New Product                        ║");
                Console.WriteLine("║  2. View All Products                      ║");
                Console.WriteLine("║  3. Update Product                         ║");
                Console.WriteLine("║  4. Delete Product                         ║");
                Console.WriteLine("║  5. Stock In                               ║");
                Console.WriteLine("║  6. Stock Out                              ║");
                Console.WriteLine("║  7. View Transaction History               ║");
                Console.WriteLine("║  8. Low Stock Report                       ║");
                Console.WriteLine("║  9. Inventory Value Report                 ║");
                Console.WriteLine("║  10. Exit                                  ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.Write("\nEnter your choice (1-10): ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        AddProduct();
                        break;
                    case "2":
                        ViewAllProducts();
                        break;
                    case "3":
                        UpdateProduct();
                        break;
                    case "4":
                        DeleteProduct();
                        break;
                    case "5":
                        StockIn();
                        break;
                    case "6":
                        StockOut();
                        break;
                    case "7":
                        ViewTransactions();
                        break;
                    case "8":
                        LowStockReport();
                        break;
                    case "9":
                        InventoryValueReport();
                        break;
                    case "10":
                        Console.WriteLine("\nThank you for using Inventory Management System!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("\n✗ Invalid choice! Please enter 1-10.");
                        break;
                }
                
                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
        
        static void AddProduct()
        {
            Console.WriteLine("\n=== Add New Product ===");
            
            Console.Write("Enter Product Name: ");
            string name = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Error: Product name cannot be empty!");
                return;
            }
            
            Console.Write("Enter Initial Quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 0)
            {
                Console.WriteLine("Error: Invalid quantity!");
                return;
            }
            
            Console.Write("Enter Price: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price < 0)
            {
                Console.WriteLine("Error: Invalid price!");
                return;
            }
            
            Console.Write("Enter Category: ");
            string category = Console.ReadLine();
            
            db.AddProduct(name, quantity, price, category);
        }
        
        static void ViewAllProducts()
        {
            Console.WriteLine("\n=== All Products ===");
            var products = db.GetAllProducts();
            
            if (products.Count == 0)
            {
                Console.WriteLine("No products in inventory.");
                return;
            }
            
            Console.WriteLine(new string('-', 90));
            foreach (var product in products)
            {
                product.DisplayInfo();
            }
            Console.WriteLine(new string('-', 90));
            Console.WriteLine($"Total Products: {products.Count}");
        }
        
        static void UpdateProduct()
        {
            Console.WriteLine("\n=== Update Product ===");
            Console.Write("Enter Product ID: ");
            
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Error: Invalid ID!");
                return;
            }
            
            Product product = db.GetProductById(id);
            if (product == null)
            {
                Console.WriteLine("Error: Product not found!");
                return;
            }
            
            Console.WriteLine("\nCurrent Details:");
            product.DisplayInfo();
            
            Console.Write($"\nNew Name [{product.ProductName}]: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
                name = product.ProductName;
            
            Console.Write($"New Price [{product.Price}]: ");
            string priceInput = Console.ReadLine();
            decimal price = string.IsNullOrWhiteSpace(priceInput) ? product.Price : decimal.Parse(priceInput);
            
            Console.Write($"New Category [{product.Category}]: ");
            string category = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(category))
                category = product.Category;
            
            db.UpdateProduct(id, name, price, category);
        }
        
        static void DeleteProduct()
        {
            Console.WriteLine("\n=== Delete Product ===");
            Console.Write("Enter Product ID: ");
            
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Error: Invalid ID!");
                return;
            }
            
            Product product = db.GetProductById(id);
            if (product == null)
            {
                Console.WriteLine("Error: Product not found!");
                return;
            }
            
            Console.WriteLine("\nProduct to delete:");
            product.DisplayInfo();
            
            Console.Write("\nAre you sure? (yes/no): ");
            if (Console.ReadLine().ToLower() == "yes")
            {
                db.DeleteProduct(id);
            }
        }
        
        static void StockIn()
        {
            Console.WriteLine("\n=== Stock In ===");
            Console.Write("Enter Product ID: ");
            
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Error: Invalid ID!");
                return;
            }
            
            Product product = db.GetProductById(id);
            if (product == null)
            {
                Console.WriteLine("Error: Product not found!");
                return;
            }
            
            product.DisplayInfo();
            
            Console.Write("\nEnter quantity to add: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.WriteLine("Error: Invalid quantity!");
                return;
            }
            
            db.StockIn(id, quantity);
        }
        
        static void StockOut()
        {
            Console.WriteLine("\n=== Stock Out ===");
            Console.Write("Enter Product ID: ");
            
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Error: Invalid ID!");
                return;
            }
            
            Product product = db.GetProductById(id);
            if (product == null)
            {
                Console.WriteLine("Error: Product not found!");
                return;
            }
            
            product.DisplayInfo();
            
            Console.Write("\nEnter quantity to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.WriteLine("Error: Invalid quantity!");
                return;
            }
            
            db.StockOut(id, quantity);
        }
        
        static void ViewTransactions()
        {
            Console.WriteLine("\n=== Transaction History ===");
            var transactions = db.GetAllTransactions();
            
            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions recorded.");
                return;
            }
            
            Console.WriteLine(new string('-', 100));
            foreach (var transaction in transactions)
            {
                transaction.DisplayInfo();
            }
            Console.WriteLine(new string('-', 100));
            Console.WriteLine($"Total Transactions: {transactions.Count}");
        }
        
        static void LowStockReport()
        {
            Console.WriteLine("\n=== Low Stock Report ===");
            Console.Write("Enter minimum quantity threshold: ");
            
            if (!int.TryParse(Console.ReadLine(), out int threshold))
            {
                Console.WriteLine("Error: Invalid threshold!");
                return;
            }
            
            var products = db.GetLowStockProducts(threshold);
            
            if (products.Count == 0)
            {
                Console.WriteLine($"\nNo products with stock <= {threshold}");
                return;
            }
            
            Console.WriteLine($"\nProducts with stock <= {threshold}:");
            Console.WriteLine(new string('-', 90));
            foreach (var product in products)
            {
                product.DisplayInfo();
            }
            Console.WriteLine(new string('-', 90));
            Console.WriteLine($"Total Low Stock Products: {products.Count}");
        }
        
        static void InventoryValueReport()
        {
            Console.WriteLine("\n=== Inventory Value Report ===");
            var products = db.GetAllProducts();
            
            if (products.Count == 0)
            {
                Console.WriteLine("No products in inventory.");
                return;
            }
            
            Console.WriteLine(new string('-', 100));
            decimal totalValue = 0;
            foreach (var product in products)
            {
                decimal productValue = product.Quantity * product.Price;
                Console.WriteLine($"ID: {product.ProductId} | {product.ProductName} | Qty: {product.Quantity} | Price: ${product.Price:F2} | Value: ${productValue:F2}");
                totalValue += productValue;
            }
            Console.WriteLine(new string('-', 100));
            Console.WriteLine($"Total Inventory Value: ${totalValue:F2}");
        }
    }
}