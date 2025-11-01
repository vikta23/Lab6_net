using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lab6_Cars.Interfaces
{
    public interface IFileWriter<T>
    {
        Task WriteAsync(string filePath, List<T> data);
    }
}