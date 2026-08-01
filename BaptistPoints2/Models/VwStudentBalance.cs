using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Keyless]
public partial class VwStudentBalance
{
    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("student_number")]
    [StringLength(20)]
    public string StudentNumber { get; set; } = null!;

    [Column("first_name")]
    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [Column("last_name")]
    [StringLength(100)]
    public string LastName { get; set; } = null!;

    [Column("current_church_id")]
    public int CurrentChurchId { get; set; }

    [Column("current_balance")]
    public int CurrentBalance { get; set; }

    [Column("last_transaction_at")]
    public DateTime? LastTransactionAt { get; set; }
}
