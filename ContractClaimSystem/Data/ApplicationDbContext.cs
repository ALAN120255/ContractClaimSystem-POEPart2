using Microsoft.EntityFrameworkCore;
using ContractClaimSystem.Models;
using System;

namespace ContractClaimSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Claim> Claims { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Claim entity
            modelBuilder.Entity<Claim>(entity =>
            {
                // Table name
                entity.ToTable("Claims");

                // Primary key
                entity.HasKey(e => e.Id);

                // Property configurations
                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.LecturerId)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.LecturerName)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.HoursWorked)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)");

                entity.Property(e => e.HourlyRate)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)");

                entity.Property(e => e.AdditionalNotes)
                    .HasMaxLength(1000);

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasConversion<string>()
                    .HasMaxLength(50);

                entity.Property(e => e.SubmittedDate)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.ProcessedDate);

                entity.Property(e => e.ProcessedBy)
                    .HasMaxLength(200);

                entity.Property(e => e.RejectionReason)
                    .HasMaxLength(1000);

                entity.Property(e => e.DocumentFileName)
                    .HasMaxLength(500);

                entity.Property(e => e.DocumentPath)
                    .HasMaxLength(1000);

                entity.Property(e => e.DocumentSize)
                    .HasDefaultValue(0);

                // Indexes for better query performance
                entity.HasIndex(e => e.LecturerId)
                    .HasDatabaseName("IX_Claims_LecturerId");

                entity.HasIndex(e => e.Status)
                    .HasDatabaseName("IX_Claims_Status");

                entity.HasIndex(e => e.SubmittedDate)
                    .HasDatabaseName("IX_Claims_SubmittedDate");

                entity.HasIndex(e => new { e.LecturerId, e.Status })
                    .HasDatabaseName("IX_Claims_LecturerId_Status");
            });

            // Seed initial data (optional)
            //SeedData(modelBuilder);
        }

        //private void SeedData(ModelBuilder modelBuilder)
        //{
        //    // Seed sample claims for testing
        //    modelBuilder.Entity<Claim>().HasData(
        //        new Claim
        //        {
        //            Id = 1,
        //            LecturerId = "LEC001",
        //            LecturerName = "Dr. Sarah Johnson",
        //            HoursWorked = 20,
        //            HourlyRate = 500,
        //            AdditionalNotes = "Introduction to Programming - Semester 1",
        //            Status = ClaimStatus.Pending,
        //            SubmittedDate = DateTime.Now.AddDays(-5)
        //        },
        //        new Claim
        //        {
        //            Id = 2,
        //            LecturerId = "LEC002",
        //            LecturerName = "Prof. Michael Chen",
        //            HoursWorked = 30,
        //            HourlyRate = 750,
        //            AdditionalNotes = "Advanced Database Systems",
        //            Status = ClaimStatus.Approved,
        //            SubmittedDate = DateTime.Now.AddDays(-10),
        //            ProcessedDate = DateTime.Now.AddDays(-3),
        //            ProcessedBy = "Manager: Jane Williams"
        //        },
        //        new Claim
        //        {
        //            Id = 3,
        //            LecturerId = "LEC003",
        //            LecturerName = "Dr. Emily Rodriguez",
        //            HoursWorked = 15,
        //            HourlyRate = 600,
        //            AdditionalNotes = "Web Development Workshop",
        //            Status = ClaimStatus.Rejected,
        //            SubmittedDate = DateTime.Now.AddDays(-8),
        //            ProcessedDate = DateTime.Now.AddDays(-2),
        //            ProcessedBy = "Coordinator: John Smith",
        //            RejectionReason = "Missing attendance register documentation"
        //        },
        //        new Claim
        //        {
        //            Id = 4,
        //            LecturerId = "LEC001",
        //            LecturerName = "Dr. Sarah Johnson",
        //            HoursWorked = 25,
        //            HourlyRate = 500,
        //            AdditionalNotes = "Data Structures Tutorial Sessions",
        //            Status = ClaimStatus.Pending,
        //            SubmittedDate = DateTime.Now.AddDays(-2)
        //        }
        //    );
        //}
    }
}