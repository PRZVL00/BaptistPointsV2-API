using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("transfers")]
[Index("ChurchId", Name = "IX_transfers_church_id")]
[Index("CreatedAt", Name = "IX_transfers_created_at")]
[Index("ReceiverStudentId", Name = "IX_transfers_receiver")]
[Index("SenderStudentId", Name = "IX_transfers_sender")]
public partial class Transfer
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("sender_student_id")]
    public int SenderStudentId { get; set; }

    [Column("receiver_student_id")]
    public int ReceiverStudentId { get; set; }

    [Column("church_id")]
    public int ChurchId { get; set; }

    [Column("points_amount")]
    public int PointsAmount { get; set; }

    [Column("notes")]
    [StringLength(300)]
    public string? Notes { get; set; }

    [Column("sender_transaction_id")]
    public int? SenderTransactionId { get; set; }

    [Column("receiver_transaction_id")]
    public int? ReceiverTransactionId { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("ChurchId")]
    [InverseProperty("Transfers")]
    public virtual Church Church { get; set; } = null!;

    [ForeignKey("ReceiverStudentId")]
    [InverseProperty("TransferReceiverStudents")]
    public virtual Student ReceiverStudent { get; set; } = null!;

    [ForeignKey("ReceiverTransactionId")]
    [InverseProperty("TransferReceiverTransactions")]
    public virtual Transaction? ReceiverTransaction { get; set; }

    [ForeignKey("SenderStudentId")]
    [InverseProperty("TransferSenderStudents")]
    public virtual Student SenderStudent { get; set; } = null!;

    [ForeignKey("SenderTransactionId")]
    [InverseProperty("TransferSenderTransactions")]
    public virtual Transaction? SenderTransaction { get; set; }
}
