using Asp_Corporative.Data;

namespace Asp_Corporative.Utilities
{
    public class Helper
    { 
        private readonly ApplicationDbContext _context;

        public Helper(ApplicationDbContext context)
        {
            _context = context;
        }

        public string Setting(string key)
        {
            var setting = _context.Settings.Where(s => s.Status == 1).FirstOrDefault(s => s.Key == key);
            return setting?.Value ?? string.Empty;
        }
    }
}
