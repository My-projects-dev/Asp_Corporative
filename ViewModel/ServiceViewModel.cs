using Asp_Corporative.Models;

namespace Asp_Corporative.ViewModel
{
    public class ServiceViewModel
    {
        public List<Faq> Faqs { get; internal set; }
        public List<CustomerReview> Reviews { get; internal set; }
        public List<Service> Services { get; internal set; }
    }
}
