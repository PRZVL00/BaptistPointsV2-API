using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("audit_logs")]
[Index("ActionType", Name = "IX_audit_action_type")]
[Index("ActorStudentId", Name = "IX_audit_actor_student")]
[Index("ActorUserId", Name = "IX_audit_actor_user")]
[Index("CreatedAt", Name = "IX_audit_created_at")]
[Index("TargetEntityType", "TargetEntityId", Name = "IX_audit_entity")]
public partial class AuditLog
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("actor_user_id")]
    public int? ActorUserId { get; set; }

    [Column("actor_student_id")]
    public int? ActorStudentId { get; set; }

    [Column("actor_role")]
    [StringLength(20)]
    public string ActorRole { get; set; } = null!;

    [Column("action_type")]
    [StringLength(100)]
    public string ActionType { get; set; } = null!;

    [Column("target_entity_type")]
    [StringLength(50)]
    public string? TargetEntityType { get; set; }

    [Column("target_entity_id")]
    public int? TargetEntityId { get; set; }

    [Column("before_state")]
    public string? BeforeState { get; set; }

    [Column("after_state")]
    public string? AfterState { get; set; }

    [Column("override_reason")]
    [StringLength(500)]
    public string? OverrideReason { get; set; }

    [Column("ip_address")]
    [StringLength(50)]
    public string? IpAddress { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("ActorStudentId")]
    [InverseProperty("AuditLogs")]
    public virtual Student? ActorStudent { get; set; }

    [ForeignKey("ActorUserId")]
    [InverseProperty("AuditLogs")]
    public virtual User? ActorUser { get; set; }
}
