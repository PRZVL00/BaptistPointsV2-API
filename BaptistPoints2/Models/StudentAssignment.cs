using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("student_assignments")]
[Index("ChurchId", Name = "IX_sa_church_id")]
[Index("EffectiveTo", Name = "IX_sa_effective_to")]
[Index("StudentId", "EffectiveTo", Name = "IX_sa_student_current")]
[Index("StudentId", Name = "IX_sa_student_id")]
public partial class StudentAssignment
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("church_id")]
    public int ChurchId { get; set; }

    [Column("ministry_id")]
    public int MinistryId { get; set; }

    [Column("classification_id")]
    public int ClassificationId { get; set; }

    [Column("effective_from")]
    public DateTime EffectiveFrom { get; set; }

    [Column("effective_to")]
    public DateTime? EffectiveTo { get; set; }

    [Column("transfer_type")]
    [StringLength(20)]
    public string TransferType { get; set; } = null!;

    [Column("transferred_by_user_id")]
    public int? TransferredByUserId { get; set; }

    [Column("notes")]
    [StringLength(500)]
    public string? Notes { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("ChurchId")]
    [InverseProperty("StudentAssignments")]
    public virtual Church Church { get; set; } = null!;

    [ForeignKey("ClassificationId")]
    [InverseProperty("StudentAssignments")]
    public virtual Classification Classification { get; set; } = null!;

    [ForeignKey("MinistryId")]
    [InverseProperty("StudentAssignments")]
    public virtual Ministry Ministry { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("StudentAssignments")]
    public virtual Student Student { get; set; } = null!;

    [ForeignKey("TransferredByUserId")]
    [InverseProperty("StudentAssignments")]
    public virtual User? TransferredByUser { get; set; }
}
