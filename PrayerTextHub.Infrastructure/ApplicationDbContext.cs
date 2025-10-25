using Microsoft.EntityFrameworkCore;
using PrayerTextHub.Infrastructure.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Infrastructure
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<PrayType> PrayTypes { get; set; }
        public DbSet<PrayCategory> PrayCategories { get; set; }
        public DbSet<Prayer> Prayers { get; set; }
        public DbSet<Tune> Tunes { get; set; }
        public DbSet<PrayBelongTo> prayBelongTos { get; set; }
        public DbSet<CopticDate> copticDates { get; set; }
        public DbSet<WeekDay> weekDays { get; set; }
        public DbSet<ChristDate> ChristDates { get; set; }
        public DbSet<HistoricalDate> HistoricalDates { get; set; }
        public DbSet<Occasion> occasions { get; set; }
        public DbSet<RelatedToSaint> RelatedToSaints { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
        public DbSet<RelatedTopic> RelatedTopics { get; set; }
        public DbSet<DedicationEvent> dedicationEvents { get; set; }
        public DbSet<AdditionalInformation> AdditionalInformations { get; set; }
        public DbSet<PrayerAttachment> PrayerAttachments { get; set; }
        public DbSet<PrayerRitual> PrayerRituals { get; set; }
        public DbSet<PrayerExplanation> PrayerExplanations { get; set; }
        public DbSet<Source> Sources { get; set; }
        public DbSet<PrayerContemplation> PrayerContemplations { get; set; }
        public DbSet<PrayerWitness> PrayerWitnesses { get; set; }
        public DbSet<PrayerAction> PrayerActions { get; set; }
        public DbSet<Text> Texts { get; set; }
        public DbSet<WordProperty> WordProperties { get; set; }
        public DbSet<Criticize> Critics { get; set; }
        public DbSet<PrayerName> prayerNames { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {



            modelBuilder.Entity<Prayer>()
                .HasMany(p => p.WeekDays)
                .WithOne(wd => wd.Prayer)
                .HasForeignKey(we => we.PrayerId);

            modelBuilder.Entity<Prayer>()
                .HasMany(p => p.RelatedToSaints)
                .WithOne(rs => rs.Prayer)
                .HasForeignKey(rs => rs.PrayerId);

            modelBuilder.Entity<Prayer>()
                .HasMany(p=>p.RelatedTopics)
                .WithOne(de => de.Prayer)
                .HasForeignKey(de=>de.PrayerId);

            modelBuilder.Entity<Prayer>()
                .HasMany(p => p.PrayerRituals)
                .WithOne(pr => pr.Prayer)
                .HasForeignKey(pr => pr.PrayerId);

            modelBuilder.Entity<Prayer>()
                .HasMany(p => p.PrayerExplanations)
                .WithOne(pe => pe.Prayer)
                .HasForeignKey(pe => pe.PrayerId);

            modelBuilder.Entity<Prayer>()
                .HasMany(p => p.PrayerContemplations)
                .WithOne(pc => pc.Prayer)
                .HasForeignKey(pc => pc.PrayerId);

            modelBuilder.Entity<Prayer>()
                .HasMany(p => p.PrayerWitnesses)
                .WithOne(pw => pw.Prayer)
                .HasForeignKey(pw => pw.PrayerId);

            modelBuilder.Entity<Text>()
           .HasMany(t => t.WordProperties)
           .WithOne(w => w.Text)
           .HasForeignKey(w => w.TextId);

            base.OnModelCreating(modelBuilder);

           
        }

    }
}
