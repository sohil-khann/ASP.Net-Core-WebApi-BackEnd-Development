using Microsoft.EntityFrameworkCore;
using WebDemo.Models;

namespace WebDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Note> Notes { get; set; }
        public DbSet<Label> Labels { get; set; }
        public DbSet<NoteLabel> NoteLabels { get; set; }
        public DbSet<Collaborator> Collaborators { get; set; }
        public DbSet<Reminder> Reminders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(user => user.Email)
                .IsUnique();

            modelBuilder.Entity<NoteLabel>()
                .HasOne(noteLabel => noteLabel.Note)
                .WithMany(note => note.NoteLabels)
                .HasForeignKey(noteLabel => noteLabel.NoteId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<NoteLabel>()
                .HasOne(noteLabel => noteLabel.Label)
                .WithMany(label => label.NoteLabels)
                .HasForeignKey(noteLabel => noteLabel.LabelId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Collaborator>()
                .HasOne(collaborator => collaborator.Note)
                .WithMany(note => note.Collaborators)
                .HasForeignKey(collaborator => collaborator.NoteId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Reminder>()
                .HasOne(reminder => reminder.Note)
                .WithMany(note => note.Reminders)
                .HasForeignKey(reminder => reminder.NoteId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
