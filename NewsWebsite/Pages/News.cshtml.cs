using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NewsWebsite.Models;

namespace NewsWebsite.Pages;

public class NewsModel : PageModel
{
    public NewsItem? CurrentNews { get; set; }

    private static readonly List<NewsItem> AllNews = new()
    {
        new NewsItem
        {
            Id = 1,
            Title = "Lorem Ipsum Dolor Sit Amet Consectetur",
            Summary = "Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium.",
            Content = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum. Curabitur pretium tincidunt lacus. Nulla gravida orci a odio. Nullam varius, turpis et commodo pharetra.",
            ImageUrl = "https://picsum.photos/seed/news1/800/400",
            PublishedDate = DateTime.Now.AddDays(-1),
            Author = "Editorial Staff"
        },
        new NewsItem
        {
            Id = 2,
            Title = "Ut Enim Ad Minima Veniam Quis Nostrum",
            Summary = "Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit.",
            Content = "Ut enim ad minima veniam, quis nostrum exercitationem ullam corporis suscipit laboriosam, nisi ut aliquid ex ea commodi consequatur. Quis autem vel eum iure reprehenderit qui in ea voluptate velit esse quam nihil molestiae consequatur, vel illum qui dolorem eum fugiat quo voluptas nulla pariatur. At vero eos et accusamus et iusto odio dignissimos ducimus qui blanditiis praesentium voluptatum deleniti atque corrupti quos dolores et quas molestias excepturi sint occaecati cupiditate non provident.",
            ImageUrl = "https://picsum.photos/seed/news2/800/400",
            PublishedDate = DateTime.Now.AddDays(-2),
            Author = "Editorial Staff"
        },
        new NewsItem
        {
            Id = 3,
            Title = "Neque Porro Quisquam Est Qui Dolorem",
            Summary = "Quis autem vel eum iure reprehenderit qui in ea voluptate velit esse quam nihil molestiae.",
            Content = "Neque porro quisquam est, qui dolorem ipsum quia dolor sit amet, consectetur, adipisci velit. Sed quia non numquam eius modi tempora incidunt ut labore et dolore magnam aliquam quaerat voluptatem. Ut enim ad minima veniam, quis nostrum exercitationem ullam corporis suscipit laboriosam. Nam libero tempore, cum soluta nobis est eligendi optio cumque nihil impedit quo minus id quod maxime placeat facere possimus, omnis voluptas assumenda est, omnis dolor repellendus.",
            ImageUrl = "https://picsum.photos/seed/news3/800/400",
            PublishedDate = DateTime.Now.AddDays(-3),
            Author = "Editorial Staff"
        },
        new NewsItem
        {
            Id = 4,
            Title = "At Vero Eos Et Accusamus Et Iusto Odio",
            Summary = "Temporibus autem quibusdam et aut officiis debitis aut rerum necessitatibus saepe eveniet.",
            Content = "At vero eos et accusamus et iusto odio dignissimos ducimus qui blanditiis praesentium voluptatum deleniti atque corrupti quos dolores et quas molestias excepturi sint occaecati cupiditate non provident, similique sunt in culpa qui officia deserunt mollitia animi, id est laborum et dolorum fuga. Et harum quidem rerum facilis est et expedita distinctio. Nam libero tempore, cum soluta nobis est eligendi optio cumque nihil impedit quo minus id quod maxime placeat facere possimus.",
            ImageUrl = "https://picsum.photos/seed/news4/800/400",
            PublishedDate = DateTime.Now.AddDays(-4),
            Author = "Editorial Staff"
        },
        new NewsItem
        {
            Id = 5,
            Title = "Itaque Earum Rerum Hic Tenetur Sapiente",
            Summary = "Ut aut reiciendis voluptatibus maiores alias consequatur aut perferendis doloribus asperiores repellat.",
            Content = "Itaque earum rerum hic tenetur a sapiente delectus, ut aut reiciendis voluptatibus maiores alias consequatur aut perferendis doloribus asperiores repellat. Hanc ego cum teneam sententiam, quid est cur verear, ne ad eam non possim accommodare nostros? Nam si propter voluptatem quae est ista laus, quae possit e macello peti? Duo Reges: constructio interrete. Sed ut omittam pericula, labores, dolorem etiam, quem optimus quisque pro patria et pro suis suscipit.",
            ImageUrl = "https://picsum.photos/seed/news5/800/400",
            PublishedDate = DateTime.Now.AddDays(-5),
            Author = "Editorial Staff"
        },
        new NewsItem
        {
            Id = 6,
            Title = "Nam Libero Tempore Cum Soluta Nobis Est",
            Summary = "Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim.",
            Content = "Nam libero tempore, cum soluta nobis est eligendi optio cumque nihil impedit quo minus id quod maxime placeat facere possimus, omnis voluptas assumenda est, omnis dolor repellendus. Temporibus autem quibusdam et aut officiis debitis aut rerum necessitatibus saepe eveniet ut et voluptates repudiandae sint et molestiae non recusandae. Itaque earum rerum hic tenetur a sapiente delectus, ut aut reiciendis voluptatibus maiores alias consequatur.",
            ImageUrl = "https://picsum.photos/seed/news6/800/400",
            PublishedDate = DateTime.Now.AddDays(-6),
            Author = "Editorial Staff"
        }
    };

    public static List<NewsItem> GetAllNews() => AllNews;

    public IActionResult OnGet(int id)
    {
        CurrentNews = AllNews.FirstOrDefault(n => n.Id == id);
        
        if (CurrentNews == null)
        {
            return RedirectToPage("/Index");
        }

        return Page();
    }
}
