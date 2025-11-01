using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json; // важливо для JsonSerializer
using System.Threading.Tasks;
using Lab6_Cars.Interfaces;

namespace Lab6_Cars.Services
{
    public class JsonFileWriter<T> : IFileWriter<T>
    {
        public async Task WriteAsync(string filePath, List<T> data)
        {
            // Створюємо або перезаписуємо файл
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                // Серіалізуємо дані у формат JSON і записуємо у файл асинхронно
                await JsonSerializer.SerializeAsync(fs, data, new JsonSerializerOptions { WriteIndented = true });
            }
        }
    }
}