using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Identity;

namespace Portfolyo.Web.Services;

/// <summary>
/// `dotnet run -- --set-admin`: asks for a user name and password and writes
/// appsettings.Local.json (git-ignored) with the password hash.
/// </summary>
public static class AdminSetup
{
    public static int Run(string contentRoot)
    {
        var path = Path.Combine(contentRoot, "appsettings.Local.json");
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Yönetici hesabı ayarı");
        Console.WriteLine("=====================");

        if (File.Exists(path))
        {
            Console.Write("Mevcut hesap değiştirilecek. Devam edilsin mi? (e/h): ");
            if (!string.Equals(Console.ReadLine()?.Trim(), "e", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Vazgeçildi, hiçbir şey değişmedi.");
                return 1;
            }
        }

        Console.Write("Kullanıcı adı [admin]: ");
        var user = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(user))
        {
            user = "admin";
        }

        var password = ReadPassword("Şifre (en az 10 karakter): ");
        if (password.Length < 10)
        {
            Console.WriteLine("Şifre en az 10 karakter olmalı. Hiçbir şey değişmedi.");
            return 1;
        }
        if (ReadPassword("Şifre (tekrar): ") != password)
        {
            Console.WriteLine("Şifreler aynı değil. Hiçbir şey değişmedi.");
            return 1;
        }

        var json = new JsonObject
        {
            ["Admin"] = new JsonObject
            {
                ["Username"] = user,
                ["PasswordHash"] = new PasswordHasher<object>().HashPassword(new object(), password)
            }
        };
        File.WriteAllText(path, json.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Kaydedildi: {path}");
        Console.WriteLine("Bu dosya GitHub'a gönderilmez. Site açıksa kapatıp yeniden başlatın.");
        return 0;
    }

    /// <summary>Reads a line without showing it; falls back to a plain read when input is redirected.</summary>
    private static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        if (Console.IsInputRedirected)
        {
            return Console.ReadLine() ?? "";
        }

        var text = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return text.ToString();
            }
            if (key.Key == ConsoleKey.Backspace)
            {
                if (text.Length > 0)
                {
                    text.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                text.Append(key.KeyChar);
                Console.Write('*');
            }
        }
    }
}
