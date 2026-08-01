using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("attendance_events")]
[Index("ChurchId", "EventDate", Name = "IX_ae_church_date")]
[Index("ChurchId", Name = "IX_ae_church_id")]
[Index("EventDate", Name = "IX_ae_event_date")]
[Index("MinistryId", Name = "IX_ae_ministry_id")]
[Index("Status", Name = "IX_ae_status")]
public partial class AttendanceEvent
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("church_id")]
    public int ChurchId { get; set; }

    [Column("ministry_id")]
    public int MinistryId { get; set; }

    [Column("classification_id")]
    public int? ClassificationId { get; set; }

    [Column("created_by_user_id")]
    public int CreatedByUserId { get; set; }

    [Column("closed_by_user_id")]
    public int? ClosedByUserId { get; set; }

    [Column("event_name")]
    [StringLength(200)]
    public string EventName { get; set; } = null!;

    [Column("event_type")]
    [StringLength(50)]
    public string EventType { get; set; } = null!;

    [Column("event_date")]
    public DateOnly EventDate { get; set; }

    [Column("start_time")]
    public TimeOnly StartTime { get; set; }

    [Column("end_time")]
    public TimeOnly? EndTime { get; set; }

    [Column("points_present")]
    public int PointsPresent { get; set; }

    [Column("points_late")]
    public int PointsLate { get; set; }

    [Column("points_absent")]
    public int PointsAbsent { get; set; }

    [Column("status")]
    [StringLength(10)]
    public string Status { get; set; } = null!;

    [Column("closed_at")]
    public DateTime? ClosedAt { get; set; }

    [Column("override_reason")]
    [StringLength(500)]
    public string? OverrideReason { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("Event")]
    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();

    [ForeignKey("ChurchId")]
    [InverseProperty("AttendanceEvents")]
    public virtual Church Church { get; set; } = null!;

    [ForeignKey("ClassificationId")]
    [InverseProperty("AttendanceEvents")]
    public virtual Classification? Classification { get; set; }

    [ForeignKey("ClosedByUserId")]
    [InverseProperty("AttendanceEventClosedByUsers")]
    public virtual User? ClosedByUser { get; set; }

    [ForeignKey("CreatedByUserId")]
    [InverseProperty("AttendanceEventCreatedByUsers")]
    public virtual User CreatedByUser { get; set; } = null!;

    [ForeignKey("MinistryId")]
    [InverseProperty("AttendanceEvents")]
    public virtual Ministry Ministry { get; set; } = null!;
}
