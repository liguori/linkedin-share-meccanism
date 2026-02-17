using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NewsWebsite.Models;
using NewsWebsite.Services;

namespace NewsWebsite.Pages.LinkedIn;

/// <summary>
/// Handles the LinkedIn OAuth 2.0 callback.
/// 
/// Flow:
/// 1. The user clicked "Share on LinkedIn" → redirected to LinkedIn for authentication
/// 2. LinkedIn redirects here with ?code=xxx&state=newsId
/// 3. We exchange the code for an access token
/// 4. We retrieve the user profile to get the person URN
/// 5. We publish the post via the Posts API
/// 6. We show the result to the user
/// </summary>
public class CallbackModel : PageModel
{
    private readonly LinkedInOAuthService _linkedInService;
    private readonly ILogger<CallbackModel> _logger;

    public bool ShareSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public int NewsId { get; set; }

    public CallbackModel(LinkedInOAuthService linkedInService, ILogger<CallbackModel> logger)
    {
        _linkedInService = linkedInService;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync(
        [FromQuery] string? code,
        [FromQuery] string? state,
        [FromQuery] string? error,
        [FromQuery(Name = "error_description")] string? errorDescription)
    {
        // Retrieve the newsId from the state
        if (int.TryParse(state, out var newsId))
        {
            NewsId = newsId;
        }

        // If LinkedIn returned an error (e.g. user denied permissions)
        if (!string.IsNullOrEmpty(error))
        {
            _logger.LogWarning("LinkedIn OAuth error: {Error} - {Description}", error, errorDescription);
            ErrorMessage = error == "user_cancelled_authorize"
                ? "You cancelled the LinkedIn authorization."
                : $"LinkedIn error: {errorDescription ?? error}";
            return Page();
        }

        if (string.IsNullOrEmpty(code))
        {
            ErrorMessage = "No authorization code received from LinkedIn.";
            return Page();
        }

        // 1. Exchange the code for an access token
        var tokenResponse = await _linkedInService.ExchangeCodeForTokenAsync(code);
        if (tokenResponse == null)
        {
            ErrorMessage = "Unable to obtain the access token from LinkedIn. Try again.";
            return Page();
        }

        // 2. Retrieve the user profile for the person URN
        var userInfo = await _linkedInService.GetUserInfoAsync(tokenResponse.AccessToken);
        if (userInfo == null)
        {
            ErrorMessage = "Unable to retrieve the LinkedIn profile. Try again.";
            return Page();
        }

        var personUrn = $"urn:li:person:{userInfo.Sub}";

        // 3. Retrieve the news to share
        var news = NewsModel.GetAllNews().FirstOrDefault(n => n.Id == NewsId);
        if (news == null)
        {
            ErrorMessage = "Article not found.";
            return Page();
        }

        // 4. Build the article URL
        var articleUrl = $"{Request.Scheme}://{Request.Host}/News/{news.Id}";

        // 5. Build the post text
        var commentary = $"📰 {news.Title}\n\n{news.Summary}\n\n👉 Read the full article:";

        // 6. Publish on LinkedIn
        var result = await _linkedInService.PublishPostAsync(
            tokenResponse.AccessToken,
            personUrn,
            commentary,
            articleUrl,
            news.Title,
            news.Summary);

        if (result.Success)
        {
            ShareSuccess = true;
            _logger.LogInformation("Post shared successfully for news {NewsId}, PostId: {PostId}", NewsId, result.PostId);
        }
        else
        {
            ErrorMessage = $"Error during publication: {result.ErrorMessage}";
        }

        return Page();
    }
}
