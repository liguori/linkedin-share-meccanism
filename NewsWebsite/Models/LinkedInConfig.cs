namespace NewsWebsite.Models;

/// <summary>
/// Configurazione OAuth 2.0 per LinkedIn
/// </summary>
public class LinkedInConfig
{
    public const string SectionName = "LinkedIn";

    /// <summary>
    /// Client ID dell'applicazione LinkedIn (dal Developer Portal)
    /// </summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// Client Secret dell'applicazione LinkedIn (dal Developer Portal)
    /// </summary>
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>
    /// URI di redirect registrato nel Developer Portal (es. https://tuosito.com/linkedin/callback)
    /// </summary>
    public string RedirectUri { get; set; } = string.Empty;

    /// <summary>
    /// Scopes OAuth richiesti. Per condividere post: "openid profile w_member_social"
    /// </summary>
    public string Scopes { get; set; } = "openid profile w_member_social";
}
