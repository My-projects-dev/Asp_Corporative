using Asp_Corporative.Models;

namespace Asp_Corporative.ViewModel
{
    public class BlogListViewModel
    {
        public List<Blog> Blogs { get; internal set; }
        public List<Service> Services { get; internal set; }
        public List<Comment> Comments { get; internal set; }
        public int CurrentPage { get; internal set; }
        public int TotalPages { get; internal set; }
    }
}
