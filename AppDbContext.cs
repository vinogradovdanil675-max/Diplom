using EmploymentHelpSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmploymentHelpSystem.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Graduate> Graduates { get; set; }
        public DbSet<Specialty> Specialties { get; set; }
        public DbSet<Employer> Employers { get; set; }
        public DbSet<Vacancy> Vacancies { get; set; }
        public DbSet<EmploymentStatus> EmploymentStatuses { get; set; }
        public DbSet<EmploymentRecord> EmploymentRecords { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Consultation> Consultations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=EmploymentHelpSystem.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка отношений
            modelBuilder.Entity<Graduate>()
                .HasOne(g => g.Specialty)
                .WithMany(s => s.Graduates)
                .HasForeignKey(g => g.SpecialtyId);

            modelBuilder.Entity<Graduate>()
                .HasOne(g => g.EmploymentStatus)
                .WithMany(es => es.Graduates)
                .HasForeignKey(g => g.EmploymentStatusId);

            modelBuilder.Entity<Vacancy>()
                .HasOne(v => v.Employer)
                .WithMany(e => e.Vacancies)
                .HasForeignKey(v => v.EmployerId);

            modelBuilder.Entity<Vacancy>()
                .HasOne(v => v.Specialty)
                .WithMany(s => s.Vacancies)
                .HasForeignKey(v => v.SpecialtyId)
                .IsRequired(false);

            modelBuilder.Entity<EmploymentRecord>()
                .HasOne(er => er.Graduate)
                .WithMany(g => g.EmploymentRecords)
                .HasForeignKey(er => er.GraduateId);

            modelBuilder.Entity<EmploymentRecord>()
                .HasOne(er => er.Employer)
                .WithMany(e => e.EmploymentRecords)
                .HasForeignKey(er => er.EmployerId);

            modelBuilder.Entity<EmploymentRecord>()
                .HasOne(er => er.Vacancy)
                .WithMany(v => v.EmploymentRecords)
                .HasForeignKey(er => er.VacancyId)
                .IsRequired(false);
        }
    }
}
