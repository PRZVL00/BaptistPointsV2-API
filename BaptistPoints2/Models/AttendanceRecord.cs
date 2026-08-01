using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("attendance_records")]
[Index("EventId", Name = "IX_ar_event_id")]
[Index("Status", Name = "IX_ar_status")]
[Index("StudentId", Name = "IX_ar_student_id")]
[Index("EventId", "StudentId", Name = "UQ_ar_one_per_student_per_event", IsUnique = true)]
public partial class AttendanceRecord
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("event_id")]
    public int EventId { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("recorded_by_user_id")]
    public int RecordedByUserId { get; set; }

    [Column("status")]
    [StringLength(10)]
    public string Status { get; set; } = null!;

    [Column("points_awarded")]
    public int PointsAwarded { get; set; }

    [Column("transaction_id")]
    public int? TransactionId { get; set; }

    [Column("recorded_at")]
    public DateTime RecordedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("EventId")]
    [InverseProperty("AttendanceRecords")]
    public virtual AttendanceEvent Event { get; set; } = null!;

    [ForeignKey("RecordedByUserId")]
    [InverseProperty("AttendanceRecords")]
    public virtual User RecordedByUser { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("AttendanceRecords")]
    public virtual Student Student { get; set; } = null!;

    [ForeignKey("TransactionId")]
    [InverseProperty("AttendanceRecords")]
    public virtual Transaction? Transaction { get; set; }
}
