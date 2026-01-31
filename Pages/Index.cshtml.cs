
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;

namespace WebApplication1.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IProductReporository _repository;

        public IndexModel(IProductReporository repository)
        {
            _repository = repository;
        }

        public void OnGet()
        {
            var products = _repository.GetProducts();
            ViewData["Products"] = products;
        }
    }
}
