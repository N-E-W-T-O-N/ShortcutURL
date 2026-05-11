using System.ComponentModel.DataAnnotations;

namespace ShortcutURL.Server;

public class UserDetails
{
    [Key]
    public string UserId { get; set; } = String.Empty ;

    public string UserName { get; set; } = string.Empty;

    [EmailAddress]
    public string UserEmail { get; set; } = string.Empty;

    public ICollection<UrlInfo> Urls { get; set; } = new List<UrlInfo>(); // Navigation
}
