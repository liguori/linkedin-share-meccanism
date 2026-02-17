using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NewsWebsite.Models;

namespace NewsWebsite.Pages;

public class IndexModel : PageModel
{
    public List<NewsItem> News { get; set; } = new();

    public void OnGet()
    {
        News = NewsModel.GetAllNews();
    }
}
