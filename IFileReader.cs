using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lab6_Cars.Interfaces
{
    public interface IFileReader<T>
    {
        Task<List<T>> ReadAsync(string filePath);
    }
}
