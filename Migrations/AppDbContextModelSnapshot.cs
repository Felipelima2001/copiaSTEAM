using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using copiaSTEAM.Data;

#nullable disable

namespace copiaSTEAM.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            modelBuilder.Entity("copiaSTEAM.Models.Jogo", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<decimal>("Preco")
                    .HasColumnType("TEXT");

                b.Property<int>("Categoria")
                    .HasColumnType("INTEGER");

                b.Property<string>("Nome")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.ToTable("Jogos");
            });

            modelBuilder.Entity("copiaSTEAM.Models.Usuario", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("Email")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("TEXT");

                b.Property<string>("Senha")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.ToTable("Usuarios");
            });

            modelBuilder.Entity("copiaSTEAM.Models.Biblioteca", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<int>("JogoId")
                    .HasColumnType("INTEGER");

                b.Property<int>("UsuarioId")
                    .HasColumnType("INTEGER");

                b.HasKey("Id");

                b.HasIndex("JogoId");

                b.HasIndex("UsuarioId", "JogoId")
                    .IsUnique();

                b.HasIndex("UsuarioId");

                b.ToTable("Bibliotecas");
            });

            modelBuilder.Entity("copiaSTEAM.Models.Avaliacao", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<int>("JogoId")
                    .HasColumnType("INTEGER");

                b.Property<int>("Nota")
                    .HasColumnType("INTEGER");

                b.Property<int>("UsuarioId")
                    .HasColumnType("INTEGER");

                b.HasKey("Id");

                b.HasIndex("JogoId");

                b.HasIndex("UsuarioId", "JogoId")
                    .IsUnique();

                b.ToTable("Avaliacoes");
            });

            modelBuilder.Entity("copiaSTEAM.Models.Biblioteca", b =>
            {
                b.HasOne("copiaSTEAM.Models.Jogo", "Jogo")
                    .WithMany("Bibliotecas")
                    .HasForeignKey("JogoId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.HasOne("copiaSTEAM.Models.Usuario", "Usuario")
                    .WithMany("Bibliotecas")
                    .HasForeignKey("UsuarioId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("copiaSTEAM.Models.Avaliacao", b =>
            {
                b.HasOne("copiaSTEAM.Models.Jogo", "Jogo")
                    .WithMany("Avaliacoes")
                    .HasForeignKey("JogoId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                b.HasOne("copiaSTEAM.Models.Usuario", "Usuario")
                    .WithMany("Avaliacoes")
                    .HasForeignKey("UsuarioId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });
        }
    }
}
