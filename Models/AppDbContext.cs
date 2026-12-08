using Microsoft.EntityFrameworkCore;

namespace Recrutement.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Tables
        public DbSet<User> Users { get; set; }
        public DbSet<Candidat> Candidats { get; set; }
        public DbSet<Recruteur> Recruteurs { get; set; }
        public DbSet<Administrateur> Administrateurs { get; set; }
        public DbSet<Offre> Offres { get; set; }
        public DbSet<Candidature> Candidatures { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Competence> Competences { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Favori> Favoris { get; set; }

        public DbSet<Entretien> Entretiens { get; set; }

        public DbSet<Evaluation> Evaluations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── User ──────────────────────────────────────────
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Nom).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Prenom).IsRequired().HasMaxLength(100);
                entity.Property(u => u.MotDePasse).IsRequired();
                entity.Property(u => u.Role).IsRequired().HasMaxLength(20);
            });

            // ── Candidat ──────────────────────────────────────
            modelBuilder.Entity<Candidat>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.HasOne(c => c.User)
                      .WithOne(u => u.Candidat)
                      .HasForeignKey<Candidat>(c => c.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Recruteur ─────────────────────────────────────
            modelBuilder.Entity<Recruteur>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.HasOne(r => r.User)
                      .WithOne(u => u.Recruteur)
                      .HasForeignKey<Recruteur>(r => r.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Administrateur ────────────────────────────────
            modelBuilder.Entity<Administrateur>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.HasOne(a => a.User)
                      .WithOne(u => u.Administrateur)
                      .HasForeignKey<Administrateur>(a => a.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Offre ─────────────────────────────────────────
            modelBuilder.Entity<Offre>(entity =>
            {
                entity.HasKey(o => o.Id);
                entity.Property(o => o.SalaireMin).HasColumnType("decimal(18,2)");
                entity.Property(o => o.SalaireMax).HasColumnType("decimal(18,2)");
                entity.HasOne(o => o.Recruteur)
                      .WithMany(r => r.Offres)
                      .HasForeignKey(o => o.RecruteurId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(o => o.Categorie)
                      .WithMany(c => c.Offres)
                      .HasForeignKey(o => o.CategorieId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Candidature ───────────────────────────────────
            modelBuilder.Entity<Candidature>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.HasOne(c => c.Candidat)
                      .WithMany(ca => ca.Candidatures)
                      .HasForeignKey(c => c.CandidatId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(c => c.Offre)
                      .WithMany(o => o.Candidatures)
                      .HasForeignKey(c => c.OffreId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(c => new { c.CandidatId, c.OffreId }).IsUnique();
            });

            // ── Competence ────────────────────────────────────
            modelBuilder.Entity<Competence>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.HasOne(c => c.Candidat)
                      .WithMany(ca => ca.Competences)
                      .HasForeignKey(c => c.CandidatId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Conversation ──────────────────────────────────
            modelBuilder.Entity<Conversation>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.HasOne(c => c.Candidat)
                      .WithMany(ca => ca.Conversations)
                      .HasForeignKey(c => c.CandidatId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(c => c.Recruteur)
                      .WithMany(r => r.Conversations)
                      .HasForeignKey(c => c.RecruteurId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(c => c.Offre)
                      .WithMany()
                      .HasForeignKey(c => c.OffreId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ── Message ───────────────────────────────────────
            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.HasOne(m => m.Conversation)
                      .WithMany(c => c.Messages)
                      .HasForeignKey(m => m.ConversationId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(m => m.Expediteur)
                      .WithMany()
                      .HasForeignKey(m => m.ExpediteurId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Notification ──────────────────────────────────
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(n => n.Id);
                entity.HasOne(n => n.User)
                      .WithMany()
                      .HasForeignKey(n => n.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Favori ────────────────────────────────────────────
            modelBuilder.Entity<Favori>(entity =>
            {
                entity.HasKey(f => f.Id);
                entity.HasOne(f => f.Candidat)
                      .WithMany(c => c.Favoris)
                      .HasForeignKey(f => f.CandidatId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(f => f.Offre)
                      .WithMany()
                      .HasForeignKey(f => f.OffreId)
                      .OnDelete(DeleteBehavior.NoAction);  // ← Change Cascade en NoAction
                entity.HasIndex(f => new { f.CandidatId, f.OffreId }).IsUnique();
            });




            // ── Entretien ─────────────────────────────────────────
            modelBuilder.Entity<Entretien>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Candidature)



                      .WithMany(c => c.Entretiens)



                      .HasForeignKey(e => e.CandidatureId)
                      .OnDelete(DeleteBehavior.NoAction);
            });



            // ── Evaluation ────────────────────────────────────────
            modelBuilder.Entity<Evaluation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Candidat)
                      .WithMany(c => c.Evaluations)
                      .HasForeignKey(e => e.CandidatId)
                      .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.Recruteur)
                      .WithMany()
                      .HasForeignKey(e => e.RecruteurId)
                      .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.Candidature)

                      
                      .WithMany(c => c.Evaluations)



                      .HasForeignKey(e => e.CandidatureId)
                      .OnDelete(DeleteBehavior.NoAction);
                entity.Property(e => e.Note)
                      .HasDefaultValue(1);
            });

            // ── Seed Catégories ───────────────────────────────
            modelBuilder.Entity<Categorie>().HasData(
                new Categorie { Id = 1, Nom = "Informatique & Tech", Description = "Développement, DevOps, Data", Icone = "bi-laptop" },
                new Categorie { Id = 2, Nom = "Marketing & Communication", Description = "Digital, SEO, contenu", Icone = "bi-megaphone" },
                new Categorie { Id = 3, Nom = "Finance & Comptabilité", Description = "Audit, contrôle de gestion", Icone = "bi-cash-stack" },
                new Categorie { Id = 4, Nom = "Design & Créatif", Description = "UI/UX, graphisme, vidéo", Icone = "bi-palette" },
                new Categorie { Id = 5, Nom = "Ressources Humaines", Description = "Recrutement, formation", Icone = "bi-people" },
                new Categorie { Id = 6, Nom = "Commercial & Ventes", Description = "Business development", Icone = "bi-graph-up" }
            );
        }
    }
}