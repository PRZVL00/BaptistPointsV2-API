using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Models;

[Table("students")]
[Index("CurrentChurchId", Name = "IX_students_current_church_id")]
[Index("CurrentClassificationId", Name = "IX_students_current_class_id")]
[Index("CurrentMinistryId", Name = "IX_students_current_ministry_id")]
[Index("LastName", "FirstName", Name = "IX_students_name")]
[Index("Status", Name = "IX_students_status")]
[Index("StudentNumber", Name = "IX_students_student_number")]
[Index("StudentNumber", Name = "UQ_students_student_number", IsUnique = true)]
[Index("Username", Name = "UQ_students_username", IsUnique = true)]
public partial class Student
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("student_number")]
    [StringLength(20)]
    public string StudentNumber { get; set; } = null!;

    [Column("username")]
    [StringLength(100)]
    public string Username { get; set; } = null!;

    [Column("password_hash")]
    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

    [Column("email")]
    [StringLength(200)]
    public string? Email { get; set; }

    [Column("first_name")]
    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [Column("middle_name")]
    [StringLength(100)]
    public string? MiddleName { get; set; }

    [Column("last_name")]
    [StringLength(100)]
    public string LastName { get; set; } = null!;

    [Column("birthdate")]
    public DateOnly Birthdate { get; set; }

    [Column("gender")]
    [StringLength(10)]
    public string Gender { get; set; } = null!;

    [Column("address")]
    [StringLength(300)]
    public string? Address { get; set; }

    [Column("barangay")]
    [StringLength(150)]
    public string? Barangay { get; set; }

    [Column("contact_number")]
    [StringLength(30)]
    public string? ContactNumber { get; set; }

    [Column("guardian_name")]
    [StringLength(150)]
    public string? GuardianName { get; set; }

    [Column("guardian_contact")]
    [StringLength(30)]
    public string? GuardianContact { get; set; }

    [Column("photo_url")]
    [StringLength(500)]
    public string? PhotoUrl { get; set; }

    [Column("current_church_id")]
    public int CurrentChurchId { get; set; }

    [Column("current_ministry_id")]
    public int CurrentMinistryId { get; set; }

    [Column("current_classification_id")]
    public int CurrentClassificationId { get; set; }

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

    [InverseProperty("Student")]
    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();

    [InverseProperty("ActorStudent")]
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    [InverseProperty("Student")]
    public virtual ICollection<ChurchTransferRequest> ChurchTransferRequests { get; set; } = new List<ChurchTransferRequest>();

    [ForeignKey("CurrentChurchId")]
    [InverseProperty("Students")]
    public virtual Church CurrentChurch { get; set; } = null!;

    [ForeignKey("CurrentClassificationId")]
    [InverseProperty("Students")]
    public virtual Classification CurrentClassification { get; set; } = null!;

    [ForeignKey("CurrentMinistryId")]
    [InverseProperty("Students")]
    public virtual Ministry CurrentMinistry { get; set; } = null!;

    [InverseProperty("RecipientStudent")]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [InverseProperty("Student")]
    public virtual ICollection<Redemption> Redemptions { get; set; } = new List<Redemption>();

    [InverseProperty("Student")]
    public virtual ICollection<StudentAssignment> StudentAssignments { get; set; } = new List<StudentAssignment>();

    [InverseProperty("Student")]
    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    [InverseProperty("ReceiverStudent")]
    public virtual ICollection<Transfer> TransferReceiverStudents { get; set; } = new List<Transfer>();

    [InverseProperty("SenderStudent")]
    public virtual ICollection<Transfer> TransferSenderStudents { get; set; } = new List<Transfer>();
}
