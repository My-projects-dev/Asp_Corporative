using Asp_Corporative.Models;

namespace Asp_Corporative.ViewModel
{
    public class PortfolioViewModel
    {
        public IEnumerable<Category> Categories { get; internal set; }
        public IEnumerable<Portfolio> Portfolios { get; internal set; }
    }
}
