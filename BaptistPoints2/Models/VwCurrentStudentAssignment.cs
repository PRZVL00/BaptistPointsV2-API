using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Keyless]
public partial class VwCurrentStudentAssignment
{
    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("church_id")]
    public int ChurchId { get; set; }

    [Column("church_name")]
    [StringLength(150)]
    public string ChurchName { get; set; } = null!;

    [Column("ministry_id")]
    public int MinistryId { get; set; }

    [Column("ministry_name")]
    [StringLength(150)]
    public string MinistryName { get; set; } = null!;

    [Column("classification_id")]
    public int ClassificationId { get; set; }

    [Column("classification_name")]
    [StringLength(150)]
    public string ClassificationName { get; set; } = null!;

    [Column("effective_from")]
    public DateTime EffectiveFrom { get; set; }

    [Column("transfer_type")]
    [StringLength(20)]
    public string TransferType { get; set; } = null!;
}
