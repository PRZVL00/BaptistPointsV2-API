using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("notifications")]
[Index("CreatedAt", Name = "IX_notif_created_at")]
[Index("RecipientStudentId", "IsRead", Name = "IX_notif_student_unread")]
[Index("RecipientUserId", "IsRead", Name = "IX_notif_user_unread")]
public partial class Notification
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("recipient_student_id")]
    public int? RecipientStudentId { get; set; }

    [Column("recipient_user_id")]
    public int? RecipientUserId { get; set; }

    [Column("trigger_event")]
    [StringLength(60)]
    public string TriggerEvent { get; set; } = null!;

    [Column("message")]
    [StringLength(500)]
    public string Message { get; set; } = null!;

    [Column("reference_type")]
    [StringLength(30)]
    public string? ReferenceType { get; set; }

    [Column("reference_id")]
    public int? ReferenceId { get; set; }

    [Column("is_read")]
    public bool IsRead { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("read_at")]
    public DateTime? ReadAt { get; set; }

    [ForeignKey("RecipientStudentId")]
    [InverseProperty("Notifications")]
    public virtual Student? RecipientStudent { get; set; }

    [ForeignKey("RecipientUserId")]
    [InverseProperty("Notifications")]
    public virtual User? RecipientUser { get; set; }
}
