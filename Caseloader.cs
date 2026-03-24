using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Judge.Models;

namespace Judge
{
    public class CaseLoader
    {
        private readonly string _filePath;

        public CaseLoader(string filePath)
        {
            _filePath = filePath;
        }

        public List<Case> LoadCases()
        {
            if (!File.Exists(_filePath))
                return new List<Case>();

            string json = File.ReadAllText(_filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<Case>>(json, options) ?? new List<Case>();
        }
    }
}