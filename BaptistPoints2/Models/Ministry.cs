using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("ministries")]
[Index("ChurchId", Name = "IX_ministries_church_id")]
[Index("ChurchId", "MinistryName", Name = "UQ_ministries_name_per_church", IsUnique = true)]
public partial class Ministry
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("church_id")]
    public int ChurchId { get; set; }

    [Column("ministry_name")]
    [StringLength(150)]
    public string MinistryName { get; set; } = null!;

    [Column("description")]
    [StringLength(500)]
    public string? Description { get; set; }

    [Column("status")]
    [StringLength(10)]
    public string Status { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("Ministry")]
    public virtual ICollection<AttendanceEvent> AttendanceEvents { get; set; } = new List<AttendanceEvent>();

    [ForeignKey("ChurchId")]
    [InverseProperty("Ministries")]
    public virtual Church Church { get; set; } = null!;

    [InverseProperty("TargetMinistry")]
    public virtual ICollection<ChurchTransferRequest> ChurchTransferRequests { get; set; } = new List<ChurchTransferRequest>();

    [InverseProperty("Ministry")]
    public virtual ICollection<Classification> Classifications { get; set; } = new List<Classification>();

    [InverseProperty("Ministry")]
    public virtual ICollection<StudentAssignment> StudentAssignments { get; set; } = new List<StudentAssignment>();

    [InverseProperty("CurrentMinistry")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
