using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modules.Nug.Models;

[Table("nug_refresh_tokens")]
public class NugRefreshToken
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [Column("user_id")]
    [StringLength(50)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [Column("token_hash")]
    [StringLength(128)]
    public string TokenHash { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("expires_at")]
    public DateTime ExpiresAt { get; set; }

    [Column("revoked_at")]
    public DateTime? RevokedAt { get; set; }

    [Column("created_by_ip")]
    [StringLength(45)]
    public string? CreatedByIp { get; set; }

    [Column("revoked_by_ip")]
    [StringLength(45)]
    public string? RevokedByIp { get; set; }

    [Column("replaced_by_token_hash")]
    [StringLength(128)]
    public string? ReplacedByTokenHash { get; set; }

    [ForeignKey(nameof(UserId))]
    public virtual NugUser? User { get; set; }

    [NotMapped]
    public bool IsActive => RevokedAt == null && DateTime.UtcNow < ExpiresAt;
}
