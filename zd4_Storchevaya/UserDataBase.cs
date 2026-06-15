using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace zd4_Storchevaya
{
    public static class UserDatabase
    {
        private static string GetFilePath() =>
            Path.Combine(FileSystem.AppDataDirectory, "users.json");

        // Загружает всех пользователей из json файла
        public static List<UserData> LoadUsers()
        {
            string path = GetFilePath();
            if (!File.Exists(path))
                return new List<UserData>();

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<UserData>>(json) ?? new List<UserData>();
        }

        // Сохраняет всех пользователей в json файл
        public static void SaveUsers(List<UserData> users)
        {
            string json = JsonSerializer.Serialize(users);
            File.WriteAllText(GetFilePath(), json);
        }

        // Ищет пользователя по имени
        public static UserData FindUser(string username)
        {
            return LoadUsers().FirstOrDefault(u => u.Username == username);
        }

        // Сохраняет или обновляет данные пользователя
        public static void SaveUser(UserData user)
        {
            var users = LoadUsers();
            var existing = users.FirstOrDefault(u => u.Username == user.Username);

            if (existing != null)
            {
                existing.Password = user.Password;
                existing.LastSum = user.LastSum;
                existing.LastTerm = user.LastTerm;
                existing.LastPaymentType = user.LastPaymentType;
                existing.LastRate = user.LastRate;
            }
            else
            {
                users.Add(user);
            }

            SaveUsers(users);
        }
    }
}