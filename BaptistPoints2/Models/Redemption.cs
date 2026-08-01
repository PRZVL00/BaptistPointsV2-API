using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("redemptions")]
[Index("StudentId", "RewardId", "RequestedAt", Name = "IX_redemptions_daily_quota")]
[Index("RewardId", Name = "IX_redemptions_reward_id")]
[Index("Status", Name = "IX_redemptions_status")]
[Index("StudentId", "RequestedAt", Name = "IX_redemptions_student_date")]
[Index("StudentId", Name = "IX_redemptions_student_id")]
public partial class Redemption
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("reward_id")]
    public int RewardId { get; set; }

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("points_cost_snapshot")]
    public int PointsCostSnapshot { get; set; }

    [Column("status")]
    [StringLength(15)]
    public string Status { get; set; } = null!;

    [Column("requested_at")]
    public DateTime RequestedAt { get; set; }

    [Column("processed_by_user_id")]
    public int? ProcessedByUserId { get; set; }

    [Column("processed_at")]
    public DateTime? ProcessedAt { get; set; }

    [Column("claimed_at")]
    public DateTime? ClaimedAt { get; set; }

    [Column("rejection_reason")]
    [StringLength(500)]
    public string? RejectionReason { get; set; }

    [Column("transaction_id")]
    public int? TransactionId { get; set; }

    [ForeignKey("ProcessedByUserId")]
    [InverseProperty("Redemptions")]
    public virtual User? ProcessedByUser { get; set; }

    [ForeignKey("RewardId")]
    [InverseProperty("Redemptions")]
    public virtual Reward Reward { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("Redemptions")]
    public virtual Student Student { get; set; } = null!;

    [ForeignKey("TransactionId")]
    [InverseProperty("Redemptions")]
    public virtual Transaction? Transaction { get; set; }
}
