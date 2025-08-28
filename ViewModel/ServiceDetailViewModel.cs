using Asp_Corporative.Models;

namespace Asp_Corporative.ViewModel
{
    public class ServiceDetailViewModel
    {
        public Service Service { get; internal set; }
        public List<Service> Services { get; internal set; }
    }
}
