using System;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Generador de Hash para Sistema de Asistencia ===");
        Console.WriteLine();
        
        // Probar diferentes contraseñas comunes
        string[] passwords = { "123456", "admin", "admin123", "password", "password123", "test", "usuario1" };
        
        foreach (string password in passwords)
        {
            string hash = HashPassword(password);
            Console.WriteLine($"Contraseña: '{password}' -> Hash: {hash}");
        }
        
        Console.WriteLine();
        Console.WriteLine("=== Hashes de la base de datos ===");
        Console.WriteLine("admin: 240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9");
        Console.WriteLine("usuario1: e606e38b0d8c19b24cf0ee3808183162ea7cd63ff7912dbb22b5e803286b4446");
    }
    
    static string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(hashedBytes).ToLower();
        }
    }
}
