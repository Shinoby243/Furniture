using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using FurnitureShop.Server.Data;
using FurnitureShop.Server.Services;
using FurnitureShop.Shared.Dtos;
using FurnitureShop.Shared.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using FurnitureShop.Server.Repositories;

namespace FurnitureShop.Server
{
    class Program
    {
        private static AppDbContext _db = new AppDbContext();

        static void Main(string[] args)
        {
            _db.Database.EnsureCreated();

            if (!_db.Furnitures.Any())
            {
                _db.Furnitures.Add(new Furniture { Name = "Диван Комфорт", Category = "Мягкая", Style = "Модерн", Price = 45000, InStock = 10 });
                _db.Furnitures.Add(new Furniture { Name = "Стул Венский", Category = "Корпусная", Style = "Классика", Price = 5000, InStock = 25 });
                _db.Furnitures.Add(new Furniture { Name = "Стол Лофт", Category = "Корпусная", Style = "Лофт", Price = 12000, InStock = 8 });
                _db.SaveChanges();
                Console.WriteLine("Добавлена тестовая мебель!");
            }

            var server = new TcpListener(IPAddress.Any, 8888);
            server.Start();
            Console.WriteLine("=== МЕБЕЛЬНЫЙ МАГАЗИН - СЕРВЕР ЗАПУЩЕН ===");
            Console.WriteLine("Порт: 8888");
            Console.WriteLine("Ожидание подключений...\n");

            while (true)
            {
                var client = server.AcceptTcpClient();
                Console.WriteLine($"[+] Подключился клиент");
                new Thread(() => HandleClient(client)).Start();
            }
        }

        static void HandleClient(TcpClient client)
        {
            using var stream = client.GetStream();
            var buffer = new byte[4096];
            var bytesRead = stream.Read(buffer, 0, buffer.Length);
            var request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine($"Команда: {request}");
            var response = ProcessRequest(request);
            var responseBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(responseBytes, 0, responseBytes.Length);
            client.Close();
            Console.WriteLine($"[-] Клиент отключился\n");
        }

        static string ProcessRequest(string request)
        {
            var parts = request.Split('|');
            var command = parts[0];
            var data = parts.Length > 1 ? parts[1] : "";

            switch (command)
            {
                case "AUTH": return Authenticate(data);
                case "GET_ALL": return GetAllFurniture();
                case "ADD_ORM": return AddFurnitureOrm(data);
                case "ADD_SQL": return AddFurnitureSql(data);
                case "UPDATE_ORM": return UpdateFurnitureOrm(data);
                case "UPDATE_SQL": return UpdateFurnitureSql(data);
                case "DELETE_ORM": return DeleteFurnitureOrm(data);
                case "DELETE_SQL": return DeleteFurnitureSql(data);
                case "SEARCH_ORM": return SearchFurnitureOrm(data);
                case "SEARCH_SQL": return SearchFurnitureSql(data);
                default: return "ERROR|Неизвестная команда";
            }
        }

        static string Authenticate(string data)
        {
            if (data.StartsWith("{")) data = data.Substring(1);
            var authReq = JsonSerializer.Deserialize<AuthRequest>(data);
            if (authReq == null) return "AUTH_FAILED";
            var user = _db.Users.FirstOrDefault(u => u.Username == authReq.Username);
            if (user != null && user.PasswordHash == PasswordHasher.HashPassword(authReq.Password))
                return $"AUTH_SUCCESS|{JsonSerializer.Serialize(new AuthResponse { Success = true, Message = "OK", Role = user.Role })}";
            return "AUTH_FAILED";
        }

        
        static string GetAllFurniture()
        {
            var repository = new FurnitureRepository(_db);
            var items = repository.GetAll();
            return $"DATA|{JsonSerializer.Serialize(items)}";
        }

        static string AddFurnitureOrm(string data)
        {
            var item = JsonSerializer.Deserialize<Furniture>(data);
            var repository = new FurnitureRepository(_db);
            repository.Add(item!);
            return "SUCCESS|Товар добавлен (ORM)";
        }

        static string UpdateFurnitureOrm(string data)
        {
            var item = JsonSerializer.Deserialize<Furniture>(data);
            var repository = new FurnitureRepository(_db);
            repository.Update(item!);
            return "SUCCESS|Товар обновлён (ORM)";
        }

        static string DeleteFurnitureOrm(string id)
        {
            var repository = new FurnitureRepository(_db);
            repository.Delete(int.Parse(id));
            return "SUCCESS|Товар удалён (ORM)";
        }

        static string SearchFurnitureOrm(string searchTerm)
        {
            var repository = new FurnitureRepository(_db);
            var results = repository.Search(searchTerm ?? "");
            return $"DATA|{JsonSerializer.Serialize(results)}";
        }

        // SQL методы
        static string AddFurnitureSql(string data)
        {
            var item = JsonSerializer.Deserialize<Furniture>(data);
            using var conn = new SqliteConnection("Data Source=furniture.db");
            conn.Open();
            var cmd = new SqliteCommand("INSERT INTO Furnitures (Name, Category, Style, Price, InStock) VALUES (@n, @c, @s, @p, @i)", conn);
            cmd.Parameters.AddWithValue("@n", item!.Name);
            cmd.Parameters.AddWithValue("@c", item.Category);
            cmd.Parameters.AddWithValue("@s", item.Style);
            cmd.Parameters.AddWithValue("@p", item.Price);
            cmd.Parameters.AddWithValue("@i", item.InStock);
            cmd.ExecuteNonQuery();
            return "SUCCESS|Товар добавлен (SQL)";
        }

        static string UpdateFurnitureSql(string data)
        {
            var item = JsonSerializer.Deserialize<Furniture>(data);
            using var conn = new SqliteConnection("Data Source=furniture.db");
            conn.Open();
            var cmd = new SqliteCommand("UPDATE Furnitures SET Name=@n, Category=@c, Style=@s, Price=@p, InStock=@i WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", item!.Id);
            cmd.Parameters.AddWithValue("@n", item.Name);
            cmd.Parameters.AddWithValue("@c", item.Category);
            cmd.Parameters.AddWithValue("@s", item.Style);
            cmd.Parameters.AddWithValue("@p", item.Price);
            cmd.Parameters.AddWithValue("@i", item.InStock);
            cmd.ExecuteNonQuery();
            return "SUCCESS|Товар обновлён (SQL)";
        }

        static string DeleteFurnitureSql(string id)
        {
            using var conn = new SqliteConnection("Data Source=furniture.db");
            conn.Open();
            var cmd = new SqliteCommand("DELETE FROM Furnitures WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", int.Parse(id));
            cmd.ExecuteNonQuery();
            return "SUCCESS|Товар удалён (SQL)";
        }

        static string SearchFurnitureSql(string searchTerm)
        {
            using var conn = new SqliteConnection("Data Source=furniture.db");
            conn.Open();
            var cmd = new SqliteCommand("SELECT * FROM Furnitures WHERE Name LIKE @s OR Category LIKE @s OR Style LIKE @s", conn);
            cmd.Parameters.AddWithValue("@s", $"%{searchTerm}%");
            using var reader = cmd.ExecuteReader();
            var results = new List<Furniture>();
            while (reader.Read())
            {
                results.Add(new Furniture
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Category = reader.GetString(2),
                    Style = reader.GetString(3),
                    Price = reader.GetDecimal(4),
                    InStock = reader.GetInt32(5)
                });
            }
            return $"DATA|{JsonSerializer.Serialize(results)}";
        }
    }
}