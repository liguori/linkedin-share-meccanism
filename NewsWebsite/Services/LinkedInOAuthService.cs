using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using NewsWebsite.Models;
using Microsoft.Extensions.Options;

namespace NewsWebsite.Services;

/// <summary>
/// Service for OAuth 2.0 and LinkedIn post publishing via Posts API.
/// 
/// Supported OAuth flow (works identically on desktop and mobile):
/// 1. Generate the authorization URL → the user is redirected to LinkedIn
/// 2. LinkedIn calls back the redirect URI with an authorization code
/// 3. Exchange the code for an access token
/// 4. Use the token to get the user profile and publish posts
/// 
/// Documentation: https://learn.microsoft.com/en-us/linkedin/shared/authentication/authorization-code-flow
/// Posts API: https://learn.microsoft.com/en-us/linkedin/marketing/community-management/shares/posts-api
/// </summary>
public class LinkedInOAuthService
{
    private readonly HttpClient _httpClient;
    private readonly LinkedInConfig _config;
    private readonly ILogger<LinkedInOAuthService> _logger;

    private const string AuthorizeUrl = "https://www.linkedin.com/oauth/v2/authorization";
    private const string TokenUrl = "https://www.linkedin.com/oauth/v2/accessToken";
    private const string UserInfoUrl = "https://api.linkedin.com/v2/userinfo";
    private const string PostsApiUrl = "https://api.linkedin.com/rest/posts";
    private const string LinkedInApiVersion = "202602";

    public LinkedInOAuthService(
        HttpClient httpClient,
        IOptions<LinkedInConfig> config,
        ILogger<LinkedInOAuthService> logger)
    {
        _httpClient = httpClient;
        _config = config.Value;
        _logger = logger;
    }

    /// <summary>
    /// Generates the LinkedIn authorization URL to which the user is redirected.
    /// </summary>
    /// <param name="state">Opaque state (e.g. newsId) to prevent CSRF and preserve context</param>
    public string GetAuthorizationUrl(string state)
    {
        var parameters = new Dictionary<string, string>
        {
            ["response_type"] = "code",
            ["client_id"] = _config.ClientId,
            ["redirect_uri"] = _config.RedirectUri,
            ["state"] = state,
            ["scope"] = _config.Scopes
        };

        var queryString = string.Join("&", parameters.Select(p =>
            $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));

        return $"{AuthorizeUrl}?{queryString}";
    }

    /// <summary>
    /// Exchanges the authorization code for an access token.
    /// </summary>
    public async Task<LinkedInTokenResponse?> ExchangeCodeForTokenAsync(string authorizationCode)
    {
        try
        {
            _logger.LogInformation("Exchanging authorization code for access token...");

            var parameters = new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["code"] = authorizationCode,
                ["client_id"] = _config.ClientId,
                ["client_secret"] = _config.ClientSecret,
                ["redirect_uri"] = _config.RedirectUri
            };

            var content = new FormUrlEncodedContent(parameters);
            var response = await _httpClient.PostAsync(TokenUrl, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Token exchange error: {StatusCode} - {Body}", response.StatusCode, responseBody);
                return null;
            }

            var tokenResponse = JsonSerializer.Deserialize<LinkedInTokenResponse>(responseBody);
            _logger.LogInformation("Access token obtained successfully (expires in {ExpiresIn}s)", tokenResponse?.ExpiresIn);
            return tokenResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exchanging code for token");
            return null;
        }
    }

    /// <summary>
    /// Gets the LinkedIn user profile (including the sub/person ID).
    /// </summary>
    public async Task<LinkedInUserInfo?> GetUserInfoAsync(string accessToken)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, UserInfoUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Profile retrieval error: {StatusCode} - {Body}", response.StatusCode, responseBody);
                return null;
            }

            return JsonSerializer.Deserialize<LinkedInUserInfo>(responseBody);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving LinkedIn user profile");
            return null;
        }
    }

    /// <summary>
    /// Publishes a post on the user's LinkedIn profile via the official Posts API.
    /// </summary>
    public async Task<LinkedInShareResult> PublishPostAsync(
        string accessToken,
        string personUrn,
        string commentary,
        string? articleUrl = null,
        string? articleTitle = null,
        string? articleDescription = null)
    {
        try
        {
            _logger.LogInformation("Publishing post on LinkedIn for {PersonUrn}...", personUrn);

            var postBody = new LinkedInPostBody
            {
                Author = personUrn,
                Commentary = commentary,
                Visibility = "PUBLIC",
                LifecycleState = "PUBLISHED",
                Distribution = new PostDistributionBody { FeedDistribution = "MAIN_FEED" }
            };

            // Add article content if present
            if (!string.IsNullOrEmpty(articleUrl))
            {
                postBody.Content = new PostContentBody
                {
                    Article = new ArticleContentBody
                    {
                        Source = articleUrl,
                        Title = articleTitle,
                        Description = articleDescription
                    }
                };
            }

            var jsonOptions = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                WriteIndented = false
            };
            var json = JsonSerializer.Serialize(postBody, jsonOptions);

            _logger.LogDebug("Request body: {Json}", json);

            var request = new HttpRequestMessage(HttpMethod.Post, PostsApiUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            request.Headers.Add("X-Restli-Protocol-Version", "2.0.0");
            request.Headers.Add("LinkedIn-Version", LinkedInApiVersion);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            _logger.LogDebug("Response: {StatusCode} - {Body}", response.StatusCode, responseBody);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Post publishing error: {StatusCode} - {Body}", response.StatusCode, responseBody);

                // Try to extract the error message from the LinkedIn JSON body
                var errorDetail = response.StatusCode.ToString();
                try
                {
                    using var errorDoc = JsonDocument.Parse(responseBody);
                    var root = errorDoc.RootElement;
                    if (root.TryGetProperty("message", out var msgProp))
                        errorDetail = msgProp.GetString() ?? errorDetail;
                    else if (root.TryGetProperty("error", out var errProp))
                        errorDetail = errProp.GetString() ?? errorDetail;
                }
                catch { /* usa il fallback statusCode */ }

                // Specific messages for common errors
                var userMessage = response.StatusCode switch
                {
                    System.Net.HttpStatusCode.UpgradeRequired => // 426
                        $"LinkedIn API version obsolete or 'Share on LinkedIn' product not enabled. " +
                        $"Verify in the LinkedIn Developer Portal (https://www.linkedin.com/developers/) that the 'Share on LinkedIn' product is approved. " +
                        $"Detail: {errorDetail}",
                    System.Net.HttpStatusCode.Forbidden => // 403
                        $"Access denied. The 'w_member_social' scope may not have been granted. Detail: {errorDetail}",
                    System.Net.HttpStatusCode.Unauthorized => // 401
                        $"Invalid or expired token. Try sharing again. Detail: {errorDetail}",
                    _ => $"LinkedIn API error ({(int)response.StatusCode}): {errorDetail}"
                };

                return new LinkedInShareResult { Success = false, ErrorMessage = userMessage };
            }

            var postId = response.Headers.Contains("x-restli-id")
                ? response.Headers.GetValues("x-restli-id").FirstOrDefault()
                : null;

            _logger.LogInformation("Post published successfully. ID: {PostId}", postId);
            return new LinkedInShareResult { Success = true, PostId = postId };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing post on LinkedIn");
            return new LinkedInShareResult { Success = false, ErrorMessage = ex.Message };
        }
    }
}

#region DTOs

public class LinkedInTokenResponse
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = string.Empty;

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }

    [JsonPropertyName("scope")]
    public string? Scope { get; set; }
}

public class LinkedInUserInfo
{
    [JsonPropertyName("sub")]
    public string Sub { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("given_name")]
    public string? GivenName { get; set; }

    [JsonPropertyName("family_name")]
    public string? FamilyName { get; set; }

    [JsonPropertyName("picture")]
    public string? Picture { get; set; }
}

public class LinkedInShareResult
{
    public bool Success { get; set; }
    public string? PostId { get; set; }
    public string? ErrorMessage { get; set; }
}

// Request body models per la Posts API
public class LinkedInPostBody
{
    [JsonPropertyName("author")]
    public string Author { get; set; } = string.Empty;

    [JsonPropertyName("commentary")]
    public string Commentary { get; set; } = string.Empty;

    [JsonPropertyName("visibility")]
    public string Visibility { get; set; } = "PUBLIC";

    [JsonPropertyName("lifecycleState")]
    public string LifecycleState { get; set; } = "PUBLISHED";

    [JsonPropertyName("distribution")]
    public PostDistributionBody Distribution { get; set; } = new();

    [JsonPropertyName("content")]
    public PostContentBody? Content { get; set; }
}

public class PostDistributionBody
{
    [JsonPropertyName("feedDistribution")]
    public string FeedDistribution { get; set; } = "MAIN_FEED";
}

public class PostContentBody
{
    [JsonPropertyName("article")]
    public ArticleContentBody? Article { get; set; }
}

public class ArticleContentBody
{
    [JsonPropertyName("source")]
    public string Source { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

#endregion
