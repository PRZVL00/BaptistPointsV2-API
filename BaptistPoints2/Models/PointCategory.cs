using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("point_categories")]
[Index("ChurchId", Name = "IX_pc_church_id")]
[Index("Status", Name = "IX_pc_status")]
[Index("ChurchId", "CategoryName", Name = "UQ_pc_name_per_church", IsUnique = true)]
public partial class PointCategory
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("church_id")]
    public int ChurchId { get; set; }

    [Column("category_name")]
    [StringLength(100)]
    public string CategoryName { get; set; } = null!;

    [Column("description")]
    [StringLength(300)]
    public string? Description { get; set; }

    [Column("applicable_type")]
    [StringLength(10)]
    public string ApplicableType { get; set; } = null!;

    [Column("status")]
    [StringLength(10)]
    public string Status { get; set; } = null!;

    [Column("is_system_default")]
    public bool IsSystemDefault { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("ChurchId")]
    [InverseProperty("PointCategories")]
    public virtual Church Church { get; set; } = null!;

    [InverseProperty("PointCategory")]
    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
