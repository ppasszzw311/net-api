using System.ComponentModel.DataAnnotations.Schema;

namespace NET_API.Models.Nug;

public class BaseNugModel
{
    [Column("created_at")]
    //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public DateTime CreateAt { get; set; } = DateTime.Now;

    [Column("updated_at")]
    //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime UpdateAt { get; set; } = DateTime.Now;
}
