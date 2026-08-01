using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("churches")]
[Index("ChurchCode", Name = "UQ_churches_code", IsUnique = true)]
[Index("ChurchName", Name = "UQ_churches_name", IsUnique = true)]
public partial class Church
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("church_name")]
    [StringLength(150)]
    public string ChurchName { get; set; } = null!;

    [Column("church_code")]
    [StringLength(20)]
    public string ChurchCode { get; set; } = null!;

    [Column("address")]
    [StringLength(300)]
    public string Address { get; set; } = null!;

    [Column("contact_number")]
    [StringLength(30)]
    public string? ContactNumber { get; set; }

    [Column("pastor_name")]
    [StringLength(150)]
    public string? PastorName { get; set; }

    [Column("logo_url")]
    [StringLength(500)]
    public string? LogoUrl { get; set; }

    [Column("status")]
    [StringLength(10)]
    public string Status { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("Church")]
    public virtual ICollection<AttendanceEvent> AttendanceEvents { get; set; } = new List<AttendanceEvent>();

    [InverseProperty("ReceivingChurch")]
    public virtual ICollection<ChurchTransferRequest> ChurchTransferRequestReceivingChurches { get; set; } = new List<ChurchTransferRequest>();

    [InverseProperty("SendingChurch")]
    public virtual ICollection<ChurchTransferRequest> ChurchTransferRequestSendingChurches { get; set; } = new List<ChurchTransferRequest>();

    [InverseProperty("Church")]
    public virtual ICollection<Ministry> Ministries { get; set; } = new List<Ministry>();

    [InverseProperty("Church")]
    public virtual ICollection<PointCategory> PointCategories { get; set; } = new List<PointCategory>();

    [InverseProperty("Church")]
    public virtual ICollection<Reward> Rewards { get; set; } = new List<Reward>();

    [InverseProperty("Church")]
    public virtual ICollection<StudentAssignment> StudentAssignments { get; set; } = new List<StudentAssignment>();

    [InverseProperty("CurrentChurch")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    [InverseProperty("Church")]
    public virtual ICollection<Transfer> Transfers { get; set; } = new List<Transfer>();

    [InverseProperty("Church")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
