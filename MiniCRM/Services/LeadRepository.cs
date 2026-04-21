using System.Text.Json;
using MiniCRM.Models;

namespace MiniCRM.Services
{
    public class LeadRepository
    {
        private readonly string _filePath;
        private readonly object _lock = new();

        public LeadRepository(IWebHostEnvironment env)
        {
            var dataDir = Path.Combine(env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(dataDir);
            _filePath = Path.Combine(dataDir, "leads.json");
        }

        private List<Lead> ReadAll()
        {
            if (!File.Exists(_filePath)) return new List<Lead>();
            try
            {
                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<Lead>>(json) ?? new List<Lead>();
            }
            catch { return new List<Lead>(); }
        }

        private void WriteAll(List<Lead> leads)
        {
            var json = JsonSerializer.Serialize(leads, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public List<Lead> GetAll()
        {
            lock (_lock) return ReadAll();
        }

        public List<Lead> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAll();
            query = query.Trim().ToLower();
            lock (_lock)
                return ReadAll()
                    .Where(l => l.Name.ToLower().Contains(query) || l.Mobile.Contains(query))
                    .ToList();
        }

        public bool MobileExists(string mobile, int excludeId = 0)
        {
            lock (_lock)
                return ReadAll().Any(l => l.Mobile == mobile && l.Id != excludeId);
        }

        public Lead? GetById(int id)
        {
            lock (_lock) return ReadAll().FirstOrDefault(l => l.Id == id);
        }

        public Lead Add(Lead lead)
        {
            lock (_lock)
            {
                var leads = ReadAll();
                lead.Id = leads.Count > 0 ? leads.Max(l => l.Id) + 1 : 1;
                lead.CreatedAt = DateTime.UtcNow;
                leads.Add(lead);
                WriteAll(leads);
                return lead;
            }
        }

        public bool Delete(int id)
        {
            lock (_lock)
            {
                var leads = ReadAll();
                var lead = leads.FirstOrDefault(l => l.Id == id);
                if (lead == null) return false;
                leads.Remove(lead);
                WriteAll(leads);
                return true;
            }
        }

        public string ExportCsv()
        {
            var leads = GetAll();
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Id,Name,Mobile,Email,Source,Status,CreatedAt");
            foreach (var l in leads)
                sb.AppendLine($"{l.Id},\"{l.Name}\",\"{l.Mobile}\",\"{l.Email}\",\"{l.Source}\",\"{l.Status}\",\"{l.CreatedAt:yyyy-MM-dd HH:mm}\"");
            return sb.ToString();
        }
    }
}
