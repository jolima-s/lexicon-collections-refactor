using LexiconCollectionsRefactor.Entities;
using LexiconCollectionsRefactor.Interfaces;
using System.Text.Json;

namespace LexiconCollectionsRefactor.Services
{
    public class FileRepository<T> : IRepository<T> where T : Vehicle
    {
        private static readonly string _filePath = Path.Combine(FindProjectRoot(), "garageData.json");
        private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
        private List<T>? _items;

        public void Add(T item)
        {
            _items?.Add(item);
            Save();
        }

        public T? Find(string arg)
        {
            _items = GetAll().ToList();
            return _items.Find(item => item.RegistrationNumber == arg.ToUpper());
        }

        public IEnumerable<T> GetAll()
        {
            try
            {
                if (!File.Exists(_filePath)) return Enumerable.Empty<T>();
                
                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<IEnumerable<T>>(json, _jsonOptions) ?? Enumerable.Empty<T>();
            }
            catch(Exception ex)
            {
                Console.WriteLine($"An error occurred while reading from file: {ex.Message}");
                return Enumerable.Empty<T>();
            }
        }

        public void Remove(T item)
        {
            _items?.Remove(item);
            Save();
        }

        public void Save()
        {
            try
            {
                var dir = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                File.WriteAllText(_filePath, JsonSerializer.Serialize(_items, _jsonOptions));
            }
            catch(Exception ex)
            {
                Console.WriteLine($"An error occurred while saving to file: {ex.Message}");
            }
        }

        private static string FindProjectRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !dir.GetFiles("*.csproj").Any())
                dir = dir.Parent;
            return dir?.FullName ?? AppContext.BaseDirectory;
        }
    }
}
