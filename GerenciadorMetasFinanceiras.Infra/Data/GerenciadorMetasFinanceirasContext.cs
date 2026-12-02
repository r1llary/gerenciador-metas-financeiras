
using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace GerenciadorMetasFinanceiras.Infra.Data
{
    public class GerenciadorMetasFinanceirasContext : DbContext
    {
        public GerenciadorMetasFinanceirasContext(
            DbContextOptions<GerenciadorMetasFinanceirasContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<MetaFinanceira> MetasFinanceiras { get; set; }

        public DbSet<Transacao> Transacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var conversorDataUtc = new ValueConverter<DateTime, DateTime>(
                data => data,
                data => DateTime.SpecifyKind(data, DateTimeKind.Utc));

            modelBuilder.Entity<Usuario>()
                .Property(usuario => usuario.DataCriacao)
                .HasConversion(conversorDataUtc);

            modelBuilder.Entity<Usuario>()
                .Property(usuario => usuario.DataAlteracao)
                .HasConversion(conversorDataUtc);

            modelBuilder.Entity<Transacao>()
                .Property(transacao => transacao.Data)
                .HasConversion(conversorDataUtc);

            modelBuilder.Entity<MetaFinanceira>()
                .HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(meta => meta.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transacao>()
                .HasOne<MetaFinanceira>()
                .WithMany()
                .HasForeignKey(transacao => transacao.MetaFinanceiraId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
