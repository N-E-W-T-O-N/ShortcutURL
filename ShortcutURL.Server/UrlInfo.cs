using System.ComponentModel.DataAnnotations;

namespace ShortcutURL.Server;

public class UrlInfo
{
    [Key]
    public Guid Id { get; set; }

    public string OriginalUrl { get; set; } = string.Empty;
    public string ShortUrl { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty ;
    public UserDetails User { get; set; } = null!;   // Navigation

    public DateTime CreatedOn { get; set; }
}
