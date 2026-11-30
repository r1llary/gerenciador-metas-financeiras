using GerenciadorMetasFinanceiras.Core.Entities;
using Microsoft.EntityFrameworkCore;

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