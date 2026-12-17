using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Kryminalisci
{
    public class JsonStorageService
    {
        private readonly string filePath;
        private readonly JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public JsonStorageService()
        {
            string directoryPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "Kryminalisci");

            Directory.CreateDirectory(directoryPath);

            filePath = Path.Combine(
                directoryPath,
                "criminals.json");
        }

        public List<Criminal> Load()
        {
            if (!File.Exists(filePath))
            {
                return new List<Criminal>();
            }

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<List<Criminal>>(
                json,
                options) ?? new List<Criminal>();
        }

        public void Save(IEnumerable<Criminal> criminals)
        {
            string json = JsonSerializer.Serialize(
                criminals,
                options);

            File.WriteAllText(filePath, json);
        }
    }
}