using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Keyless]
public partial class VwDailyRedemptionTotal
{
    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("reward_id")]
    public int RewardId { get; set; }

    [Column("redemption_date")]
    public DateOnly? RedemptionDate { get; set; }

    [Column("total_quantity_today")]
    public int? TotalQuantityToday { get; set; }
}
