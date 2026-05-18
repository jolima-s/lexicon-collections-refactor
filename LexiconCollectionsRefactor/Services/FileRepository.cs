using LexiconCollectionsRefactor.Entities;
using LexiconCollectionsRefactor.Interfaces;
using System.Text.Json;

namespace LexiconCollectionsRefactor.Services
{
    public class FileRepository<T> : IRepository<T> where T : Vehicle
    {
        private static readonly string _filePath = Path.Combine(FindProjectRoot(), "garageData.json");
        private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
        private IEnumerable<T>? _items;

        public IEnumerable<T> GetAll()
        {
            try
            {
                if (!File.Exists(_filePath)) return Enumerable.Empty<T>();

                var json = File.ReadAllText(_filePath);
                _items = JsonSerializer.Deserialize<IEnumerable<T>>(json, _jsonOptions) ?? Enumerable.Empty<T>();
                return _items;
            }
            catch (Exception ex)
            {
                return Enumerable.Empty<T>();
            }
        }

        public bool Save(IEnumerable<T> items)
        {
            try
            {
                _items = items;
                var dir = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                File.WriteAllText(_filePath, JsonSerializer.Serialize(_items, _jsonOptions));
                return true;
            }
            catch (Exception ex)
            {
                return false;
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
