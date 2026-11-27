using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace DAL
{
    public class EntityContext
    {
        private readonly string _filePath;

        public EntityContext(string filePath = "students.json")
        {
            _filePath = filePath;
        }

        public void SaveAll(List<Student> students)
        {
            string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json, Encoding.UTF8);
        }

        public List<Student> LoadAll()
        {
            if (!File.Exists(_filePath))
                return new List<Student>();

            string json = File.ReadAllText(_filePath, Encoding.UTF8);
            return JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
        }

        public void DeleteDatabase()
        {
            if (File.Exists(_filePath))
                File.Delete(_filePath);
        }
    }
}