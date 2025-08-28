using Asp_Corporative.Models;

namespace Asp_Corporative.ViewModel
{
    internal class HomeViewModel
    {
        public List<Blog> Blogs { get; internal set; }
        public List<Service> Services { get; internal set; }
        public About About { get; internal set; }
        public List<Category> Categories { get; internal set; }
        public Offer? Offer { get; internal set; }
        public Chart? Chart { get; internal set; }
        public List<Comment> Comments { get; internal set; }
        public List<Slider> Sliders { get; internal set; }
        public List<Intention> Goals { get; set; }
        public List<Team> Teams { get; internal set; }
        public List<About> Abouts { get; internal set; }
        public List<Portfolio> Portfolios { get; internal set; }
    }
}