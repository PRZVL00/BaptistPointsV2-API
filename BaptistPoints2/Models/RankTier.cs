using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("rank_tiers")]
[Index("RankOrder", Name = "UQ_rank_tiers_order", IsUnique = true)]
[Index("Title", Name = "UQ_rank_tiers_title", IsUnique = true)]
public partial class RankTier
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("rank_order")]
    public int RankOrder { get; set; }

    [Column("title")]
    [StringLength(50)]
    public string Title { get; set; } = null!;

    [Column("min_points")]
    public long MinPoints { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}
