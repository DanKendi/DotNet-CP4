using Microsoft.EntityFrameworkCore;
using ToyStoreAPI.Models;

namespace ToyStoreAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Brinquedo> Brinquedos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Brinquedo>(entity =>
            {
                entity.ToTable("TDS_TB_BRINQUEDOS");
                entity.HasKey(e => e.IdBrinquedo);

                entity.Property(e => e.IdBrinquedo)
                    .HasColumnName("ID_BRINQUEDO")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.NomeBrinquedo)
                    .HasColumnName("NOME_BRINQUEDO")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.TipoBrinquedo)
                    .HasColumnName("TIPO_BRINQUEDO")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.Classificacao)
                    .HasColumnName("CLASSIFICACAO")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(e => e.Tamanho)
                    .HasColumnName("TAMANHO")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(e => e.Preco)
                    .HasColumnName("PRECO")
                    .HasColumnType("NUMBER(10,2)")
                    .IsRequired();
            });
        }
    }
}
