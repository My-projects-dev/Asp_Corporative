using Asp_Corporative.Models;

namespace Asp_Corporative.ViewModel
{
    public class AboutViewModel
    {
        public List<About> Abouts { get; internal set; }
        public List<Team> Teams { get; internal set; }
        public List<Service> Services { get; internal set; }
    }
}
