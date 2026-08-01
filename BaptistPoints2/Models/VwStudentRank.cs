using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Keyless]
public partial class VwStudentRank
{
    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("student_number")]
    [StringLength(20)]
    public string StudentNumber { get; set; } = null!;

    [Column("first_name")]
    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [Column("last_name")]
    [StringLength(100)]
    public string LastName { get; set; } = null!;

    [Column("current_church_id")]
    public int CurrentChurchId { get; set; }

    [Column("lifetime_earned")]
    public int LifetimeEarned { get; set; }

    [Column("rank_order")]
    public int? RankOrder { get; set; }

    [Column("rank_title")]
    [StringLength(50)]
    public string? RankTitle { get; set; }
}
