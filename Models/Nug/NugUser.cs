using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NET_API.Models.Nug;

[Table("nug_users")]
public class NugUser : BaseNugModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("uuid")]
    public Guid UUID { get; private set; }

    [Required]
    [Column("id")]
    [StringLength(50)]
    public required string Id { get; set; }

    [Required]
    [Column("password")]
    public required string Password { get; set; }

    [Column("name")]
    [StringLength(100)]
    public string Name { get; set; }

    [Column("phone")]
    [StringLength(20)]
    public string Phone { get; set; }

    [Column("address")]
    [StringLength(255)]
    public string Address { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

}
