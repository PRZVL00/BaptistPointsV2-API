using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("users")]
[Index("ChurchId", Name = "IX_users_church_id")]
[Index("Role", Name = "IX_users_role")]
[Index("Email", Name = "UQ_users_email", IsUnique = true)]
[Index("Username", Name = "UQ_users_username", IsUnique = true)]
public partial class User
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("church_id")]
    public int? ChurchId { get; set; }

    [Column("username")]
    [StringLength(100)]
    public string Username { get; set; } = null!;

    [Column("email")]
    [StringLength(200)]
    public string Email { get; set; } = null!;

    [Column("password_hash")]
    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

    [Column("role")]
    [StringLength(20)]
    public string Role { get; set; } = null!;

    [Column("status")]
    [StringLength(10)]
    public string Status { get; set; } = null!;

    [Column("is_first_login")]
    public bool IsFirstLogin { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [Column("last_login_at")]
    public DateTime? LastLoginAt { get; set; }

    [Column("reset_token")]
    [StringLength(255)]
    public string? ResetToken { get; set; }

    [Column("reset_token_expires_at")]
    public DateTime? ResetTokenExpiresAt { get; set; }

    [InverseProperty("ClosedByUser")]
    public virtual ICollection<AttendanceEvent> AttendanceEventClosedByUsers { get; set; } = new List<AttendanceEvent>();

    [InverseProperty("CreatedByUser")]
    public virtual ICollection<AttendanceEvent> AttendanceEventCreatedByUsers { get; set; } = new List<AttendanceEvent>();

    [InverseProperty("RecordedByUser")]
    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();

    [InverseProperty("ActorUser")]
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    [ForeignKey("ChurchId")]
    [InverseProperty("Users")]
    public virtual Church? Church { get; set; }

    [InverseProperty("RequestedByAdmin")]
    public virtual ICollection<ChurchTransferRequest> ChurchTransferRequestRequestedByAdmins { get; set; } = new List<ChurchTransferRequest>();

    [InverseProperty("ReviewedByUser")]
    public virtual ICollection<ChurchTransferRequest> ChurchTransferRequestReviewedByUsers { get; set; } = new List<ChurchTransferRequest>();

    [InverseProperty("RecipientUser")]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [InverseProperty("ProcessedByUser")]
    public virtual ICollection<Redemption> Redemptions { get; set; } = new List<Redemption>();

    [InverseProperty("TransferredByUser")]
    public virtual ICollection<StudentAssignment> StudentAssignments { get; set; } = new List<StudentAssignment>();
}
