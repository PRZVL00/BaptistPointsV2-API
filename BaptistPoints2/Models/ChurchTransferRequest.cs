using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("church_transfer_requests")]
[Index("ReceivingChurchId", Name = "IX_ctr_receiving_church")]
[Index("SendingChurchId", Name = "IX_ctr_sending_church")]
[Index("Status", Name = "IX_ctr_status")]
[Index("StudentId", Name = "IX_ctr_student_id")]
public partial class ChurchTransferRequest
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("sending_church_id")]
    public int SendingChurchId { get; set; }

    [Column("receiving_church_id")]
    public int ReceivingChurchId { get; set; }

    [Column("target_ministry_id")]
    public int TargetMinistryId { get; set; }

    [Column("target_classification_id")]
    public int TargetClassificationId { get; set; }

    [Column("requested_by_admin_id")]
    public int RequestedByAdminId { get; set; }

    [Column("reviewed_by_user_id")]
    public int? ReviewedByUserId { get; set; }

    [Column("request_reason")]
    [StringLength(500)]
    public string? RequestReason { get; set; }

    [Column("status")]
    [StringLength(15)]
    public string Status { get; set; } = null!;

    [Column("reviewed_at")]
    public DateTime? ReviewedAt { get; set; }

    [Column("rejection_reason")]
    [StringLength(500)]
    public string? RejectionReason { get; set; }

    [Column("completed_at")]
    public DateTime? CompletedAt { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("ReceivingChurchId")]
    [InverseProperty("ChurchTransferRequestReceivingChurches")]
    public virtual Church ReceivingChurch { get; set; } = null!;

    [ForeignKey("RequestedByAdminId")]
    [InverseProperty("ChurchTransferRequestRequestedByAdmins")]
    public virtual User RequestedByAdmin { get; set; } = null!;

    [ForeignKey("ReviewedByUserId")]
    [InverseProperty("ChurchTransferRequestReviewedByUsers")]
    public virtual User? ReviewedByUser { get; set; }

    [ForeignKey("SendingChurchId")]
    [InverseProperty("ChurchTransferRequestSendingChurches")]
    public virtual Church SendingChurch { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("ChurchTransferRequests")]
    public virtual Student Student { get; set; } = null!;

    [ForeignKey("TargetClassificationId")]
    [InverseProperty("ChurchTransferRequests")]
    public virtual Classification TargetClassification { get; set; } = null!;

    [ForeignKey("TargetMinistryId")]
    [InverseProperty("ChurchTransferRequests")]
    public virtual Ministry TargetMinistry { get; set; } = null!;
}
