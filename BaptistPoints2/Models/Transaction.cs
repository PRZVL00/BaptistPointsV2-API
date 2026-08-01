using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("transactions")]
[Index("CreatedAt", Name = "IX_transactions_created_at")]
[Index("IsReversed", Name = "IX_transactions_is_reversed")]
[Index("ReferenceType", "ReferenceId", Name = "IX_transactions_reference")]
[Index("Source", Name = "IX_transactions_source")]
[Index("StudentId", Name = "IX_transactions_student_id")]
[Index("StudentId", "CreatedAt", Name = "IX_transactions_student_timeline")]
[Index("TransactionType", Name = "IX_transactions_type")]
public partial class Transaction
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("point_category_id")]
    public int PointCategoryId { get; set; }

    [Column("transaction_type")]
    [StringLength(20)]
    public string TransactionType { get; set; } = null!;

    [Column("source")]
    [StringLength(10)]
    public string Source { get; set; } = null!;

    [Column("points")]
    public int Points { get; set; }

    [Column("balance_after")]
    public int BalanceAfter { get; set; }

    [Column("reference_type")]
    [StringLength(30)]
    public string? ReferenceType { get; set; }

    [Column("reference_id")]
    public int? ReferenceId { get; set; }

    [Column("notes")]
    [StringLength(500)]
    public string? Notes { get; set; }

    [Column("created_by")]
    [StringLength(100)]
    public string CreatedBy { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("is_reversed")]
    public bool IsReversed { get; set; }

    [Column("reversed_by_transaction_id")]
    public int? ReversedByTransactionId { get; set; }

    [InverseProperty("Transaction")]
    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();

    [InverseProperty("ReversedByTransaction")]
    public virtual ICollection<Transaction> InverseReversedByTransaction { get; set; } = new List<Transaction>();

    [ForeignKey("PointCategoryId")]
    [InverseProperty("Transactions")]
    public virtual PointCategory PointCategory { get; set; } = null!;

    [InverseProperty("Transaction")]
    public virtual ICollection<Redemption> Redemptions { get; set; } = new List<Redemption>();

    [ForeignKey("ReversedByTransactionId")]
    [InverseProperty("InverseReversedByTransaction")]
    public virtual Transaction? ReversedByTransaction { get; set; }

    [ForeignKey("StudentId")]
    [InverseProperty("Transactions")]
    public virtual Student Student { get; set; } = null!;

    [InverseProperty("ReceiverTransaction")]
    public virtual ICollection<Transfer> TransferReceiverTransactions { get; set; } = new List<Transfer>();

    [InverseProperty("SenderTransaction")]
    public virtual ICollection<Transfer> TransferSenderTransactions { get; set; } = new List<Transfer>();
}
