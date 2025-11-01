using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Lab6_Cars.Interfaces;

namespace Lab6_Cars.Services
{
    public class JsonFileReader<T> : IFileReader<T>
    {
        public async Task<List<T>> ReadAsync(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return new List<T>(); 
            }

            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                var result = await JsonSerializer.DeserializeAsync<List<T>>(fs);
                return result ?? new List<T>();
            }
        }
    }
}