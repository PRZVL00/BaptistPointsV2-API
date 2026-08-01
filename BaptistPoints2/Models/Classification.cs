using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("classifications")]
[Index("MinistryId", Name = "IX_classifications_ministry_id")]
[Index("MinistryId", "ClassificationName", Name = "UQ_classifications_name_per_ministry", IsUnique = true)]
public partial class Classification
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("ministry_id")]
    public int MinistryId { get; set; }

    [Column("classification_name")]
    [StringLength(150)]
    public string ClassificationName { get; set; } = null!;

    [Column("description")]
    [StringLength(500)]
    public string? Description { get; set; }

    [Column("status")]
    [StringLength(10)]
    public string Status { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("Classification")]
    public virtual ICollection<AttendanceEvent> AttendanceEvents { get; set; } = new List<AttendanceEvent>();

    [InverseProperty("TargetClassification")]
    public virtual ICollection<ChurchTransferRequest> ChurchTransferRequests { get; set; } = new List<ChurchTransferRequest>();

    [ForeignKey("MinistryId")]
    [InverseProperty("Classifications")]
    public virtual Ministry Ministry { get; set; } = null!;

    [InverseProperty("Classification")]
    public virtual ICollection<StudentAssignment> StudentAssignments { get; set; } = new List<StudentAssignment>();

    [InverseProperty("CurrentClassification")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
