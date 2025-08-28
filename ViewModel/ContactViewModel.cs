using Asp_Corporative.Models;

namespace Asp_Corporative.ViewModel
{
    public class ContactViewModel
    {
        public List<Service> Services { get; internal set; }
        public List<Comment> Comments { get; internal set; }
    }
}
