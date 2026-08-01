using System;
using System.Collections.Generic;
using BaptistPoints2.Models;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AttendanceEvent> AttendanceEvents { get; set; }

    public virtual DbSet<AttendanceRecord> AttendanceRecords { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Church> Churches { get; set; }

    public virtual DbSet<ChurchTransferRequest> ChurchTransferRequests { get; set; }

    public virtual DbSet<Classification> Classifications { get; set; }

    public virtual DbSet<Ministry> Ministries { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<PointCategory> PointCategories { get; set; }

    public virtual DbSet<RankTier> RankTiers { get; set; }

    public virtual DbSet<Redemption> Redemptions { get; set; }

    public virtual DbSet<Reward> Rewards { get; set; }

    public virtual DbSet<RewardCategory> RewardCategories { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentAssignment> StudentAssignments { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<Transfer> Transfers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VwCurrentStudentAssignment> VwCurrentStudentAssignments { get; set; }

    public virtual DbSet<VwDailyRedemptionTotal> VwDailyRedemptionTotals { get; set; }

    public virtual DbSet<VwStudentBalance> VwStudentBalances { get; set; }

    public virtual DbSet<VwStudentRank> VwStudentRanks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AttendanceEvent>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_ae_created_at");
            entity.Property(e => e.PointsLate).HasDefaultValue(50, "DF_ae_points_late");
            entity.Property(e => e.PointsPresent).HasDefaultValue(100, "DF_ae_points_present");
            entity.Property(e => e.Status).HasDefaultValue("Draft", "DF_ae_status");

            entity.HasOne(d => d.Church).WithMany(p => p.AttendanceEvents)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ae_church");

            entity.HasOne(d => d.Classification).WithMany(p => p.AttendanceEvents).HasConstraintName("FK_ae_classification");

            entity.HasOne(d => d.ClosedByUser).WithMany(p => p.AttendanceEventClosedByUsers).HasConstraintName("FK_ae_closed_by");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.AttendanceEventCreatedByUsers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ae_created_by");

            entity.HasOne(d => d.Ministry).WithMany(p => p.AttendanceEvents)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ae_ministry");
        });

        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
            entity.Property(e => e.RecordedAt).HasDefaultValueSql("(getutcdate())", "DF_ar_recorded_at");

            entity.HasOne(d => d.Event).WithMany(p => p.AttendanceRecords)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ar_event");

            entity.HasOne(d => d.RecordedByUser).WithMany(p => p.AttendanceRecords)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ar_recorded_by");

            entity.HasOne(d => d.Student).WithMany(p => p.AttendanceRecords)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ar_student");

            entity.HasOne(d => d.Transaction).WithMany(p => p.AttendanceRecords).HasConstraintName("FK_ar_transaction");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_audit_created_at");

            entity.HasOne(d => d.ActorStudent).WithMany(p => p.AuditLogs).HasConstraintName("FK_audit_student");

            entity.HasOne(d => d.ActorUser).WithMany(p => p.AuditLogs).HasConstraintName("FK_audit_user");
        });

        modelBuilder.Entity<Church>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_churches_created_at");
            entity.Property(e => e.Status).HasDefaultValue("Active", "DF_churches_status");
        });

        modelBuilder.Entity<ChurchTransferRequest>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_ctr_created_at");
            entity.Property(e => e.Status).HasDefaultValue("Pending", "DF_ctr_status");

            entity.HasOne(d => d.ReceivingChurch).WithMany(p => p.ChurchTransferRequestReceivingChurches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ctr_receiving_church");

            entity.HasOne(d => d.RequestedByAdmin).WithMany(p => p.ChurchTransferRequestRequestedByAdmins)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ctr_requested_by");

            entity.HasOne(d => d.ReviewedByUser).WithMany(p => p.ChurchTransferRequestReviewedByUsers).HasConstraintName("FK_ctr_reviewed_by");

            entity.HasOne(d => d.SendingChurch).WithMany(p => p.ChurchTransferRequestSendingChurches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ctr_sending_church");

            entity.HasOne(d => d.Student).WithMany(p => p.ChurchTransferRequests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ctr_student");

            entity.HasOne(d => d.TargetClassification).WithMany(p => p.ChurchTransferRequests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ctr_target_classification");

            entity.HasOne(d => d.TargetMinistry).WithMany(p => p.ChurchTransferRequests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ctr_target_ministry");
        });

        modelBuilder.Entity<Classification>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_classifications_created_at");
            entity.Property(e => e.Status).HasDefaultValue("Active", "DF_classifications_status");

            entity.HasOne(d => d.Ministry).WithMany(p => p.Classifications)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_classifications_ministry");
        });

        modelBuilder.Entity<Ministry>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_ministries_created_at");
            entity.Property(e => e.Status).HasDefaultValue("Active", "DF_ministries_status");

            entity.HasOne(d => d.Church).WithMany(p => p.Ministries)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ministries_church");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_notifications_created_at");

            entity.HasOne(d => d.RecipientStudent).WithMany(p => p.Notifications).HasConstraintName("FK_notifications_student");

            entity.HasOne(d => d.RecipientUser).WithMany(p => p.Notifications).HasConstraintName("FK_notifications_user");
        });

        modelBuilder.Entity<PointCategory>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_pc_created_at");
            entity.Property(e => e.Status).HasDefaultValue("Active", "DF_pc_status");

            entity.HasOne(d => d.Church).WithMany(p => p.PointCategories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pc_church");
        });

        modelBuilder.Entity<RankTier>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_rank_tiers_created_at");
        });

        modelBuilder.Entity<Redemption>(entity =>
        {
            entity.Property(e => e.Quantity).HasDefaultValue(1, "DF_redemptions_qty");
            entity.Property(e => e.RequestedAt).HasDefaultValueSql("(getutcdate())", "DF_redemptions_requested_at");
            entity.Property(e => e.Status).HasDefaultValue("Pending", "DF_redemptions_status");

            entity.HasOne(d => d.ProcessedByUser).WithMany(p => p.Redemptions).HasConstraintName("FK_redemptions_processed_by");

            entity.HasOne(d => d.Reward).WithMany(p => p.Redemptions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_redemptions_reward");

            entity.HasOne(d => d.Student).WithMany(p => p.Redemptions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_redemptions_student");

            entity.HasOne(d => d.Transaction).WithMany(p => p.Redemptions).HasConstraintName("FK_redemptions_transaction");
        });

        modelBuilder.Entity<Reward>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_rewards_created_at");
            entity.Property(e => e.Status).HasDefaultValue("Available", "DF_rewards_status");

            entity.HasOne(d => d.Church).WithMany(p => p.Rewards)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_rewards_church");

            entity.HasOne(d => d.RewardCategory).WithMany(p => p.Rewards)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_rewards_category");
        });

        modelBuilder.Entity<RewardCategory>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_rc_created_at");
            entity.Property(e => e.Status).HasDefaultValue("Active", "DF_rc_status");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_students_created_at");
            entity.Property(e => e.IsFirstLogin).HasDefaultValue(true, "DF_students_first_login");
            entity.Property(e => e.Status).HasDefaultValue("Active", "DF_students_status");

            entity.HasOne(d => d.CurrentChurch).WithMany(p => p.Students)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_students_church");

            entity.HasOne(d => d.CurrentClassification).WithMany(p => p.Students)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_students_classification");

            entity.HasOne(d => d.CurrentMinistry).WithMany(p => p.Students)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_students_ministry");
        });

        modelBuilder.Entity<StudentAssignment>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_student_assignments_created_at");

            entity.HasOne(d => d.Church).WithMany(p => p.StudentAssignments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sa_church");

            entity.HasOne(d => d.Classification).WithMany(p => p.StudentAssignments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sa_classification");

            entity.HasOne(d => d.Ministry).WithMany(p => p.StudentAssignments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sa_ministry");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentAssignments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sa_student");

            entity.HasOne(d => d.TransferredByUser).WithMany(p => p.StudentAssignments).HasConstraintName("FK_sa_user");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_transactions_created_at");

            entity.HasOne(d => d.PointCategory).WithMany(p => p.Transactions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_transactions_category");

            entity.HasOne(d => d.ReversedByTransaction).WithMany(p => p.InverseReversedByTransaction).HasConstraintName("FK_transactions_reversal");

            entity.HasOne(d => d.Student).WithMany(p => p.Transactions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_transactions_student");
        });

        modelBuilder.Entity<Transfer>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_transfers_created_at");

            entity.HasOne(d => d.Church).WithMany(p => p.Transfers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_transfers_church");

            entity.HasOne(d => d.ReceiverStudent).WithMany(p => p.TransferReceiverStudents)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_transfers_receiver");

            entity.HasOne(d => d.ReceiverTransaction).WithMany(p => p.TransferReceiverTransactions).HasConstraintName("FK_transfers_receiver_tx");

            entity.HasOne(d => d.SenderStudent).WithMany(p => p.TransferSenderStudents)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_transfers_sender");

            entity.HasOne(d => d.SenderTransaction).WithMany(p => p.TransferSenderTransactions).HasConstraintName("FK_transfers_sender_tx");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())", "DF_users_created_at");
            entity.Property(e => e.IsFirstLogin).HasDefaultValue(true, "DF_users_first_login");
            entity.Property(e => e.Status).HasDefaultValue("Active", "DF_users_status");

            entity.HasOne(d => d.Church).WithMany(p => p.Users).HasConstraintName("FK_users_church");
        });

        modelBuilder.Entity<VwCurrentStudentAssignment>(entity =>
        {
            entity.ToView("vw_current_student_assignments");
        });

        modelBuilder.Entity<VwDailyRedemptionTotal>(entity =>
        {
            entity.ToView("vw_daily_redemption_totals");
        });

        modelBuilder.Entity<VwStudentBalance>(entity =>
        {
            entity.ToView("vw_student_balances");
        });

        modelBuilder.Entity<VwStudentRank>(entity =>
        {
            entity.ToView("vw_student_ranks");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
