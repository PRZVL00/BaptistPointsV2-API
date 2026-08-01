using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("rewards")]
[Index("RewardCategoryId", Name = "IX_rewards_category_id")]
[Index("ChurchId", Name = "IX_rewards_church_id")]
[Index("ChurchId", "Status", Name = "IX_rewards_church_status")]
[Index("Status", Name = "IX_rewards_status")]
public partial class Reward
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("church_id")]
    public int ChurchId { get; set; }

    [Column("reward_category_id")]
    public int RewardCategoryId { get; set; }

    [Column("reward_name")]
    [StringLength(200)]
    public string RewardName { get; set; } = null!;

    [Column("description")]
    [StringLength(500)]
    public string? Description { get; set; }

    [Column("image_url")]
    [StringLength(500)]
    public string? ImageUrl { get; set; }

    [Column("stock")]
    public int Stock { get; set; }

    [Column("cost_in_points")]
    public int CostInPoints { get; set; }

    [Column("status")]
    [StringLength(15)]
    public string Status { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("ChurchId")]
    [InverseProperty("Rewards")]
    public virtual Church Church { get; set; } = null!;

    [InverseProperty("Reward")]
    public virtual ICollection<Redemption> Redemptions { get; set; } = new List<Redemption>();

    [ForeignKey("RewardCategoryId")]
    [InverseProperty("Rewards")]
    public virtual RewardCategory RewardCategory { get; set; } = null!;
}
