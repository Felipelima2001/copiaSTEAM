using copiaSTEAM.Models;
using Microsoft.EntityFrameworkCore;

namespace copiaSTEAM.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Jogo> Jogos { get; set; } = null!;
        public DbSet<Biblioteca> Bibliotecas { get; set; } = null!;
        public DbSet<Avaliacao> Avaliacoes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(u => u.Senha)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasMany(u => u.Bibliotecas)
                    .WithOne(b => b.Usuario)
                    .HasForeignKey(b => b.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(u => u.Avaliacoes)
                    .WithOne(a => a.Usuario)
                    .HasForeignKey(a => a.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Jogo>(entity =>
            {
                entity.HasKey(j => j.Id);
                entity.Property(j => j.Nome)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(j => j.Preco)
                    .IsRequired();
                entity.Property(j => j.Categoria)
                    .IsRequired();

                entity.HasMany(j => j.Bibliotecas)
                    .WithOne(b => b.Jogo)
                    .HasForeignKey(b => b.JogoId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(j => j.Avaliacoes)
                    .WithOne(a => a.Jogo)
                    .HasForeignKey(a => a.JogoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Biblioteca>(entity =>
            {
                entity.HasKey(b => b.Id);
                entity.HasIndex(b => new { b.UsuarioId, b.JogoId })
                    .IsUnique();
            });

            modelBuilder.Entity<Avaliacao>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Nota)
                    .IsRequired();
                entity.HasIndex(a => new { a.UsuarioId, a.JogoId })
                    .IsUnique();
            });
        }
    }
}
