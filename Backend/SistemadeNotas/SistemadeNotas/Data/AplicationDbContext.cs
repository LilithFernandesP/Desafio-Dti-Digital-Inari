using Microsoft.EntityFrameworkCore;
using SistemadeNotas.models.Entities;

namespace SistemadeNotas.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Nota> Notas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Aluno>()
                .HasMany(a => a.Notas)
                .WithOne(n => n.Aluno)
                .HasForeignKey(n => n.AlunoId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade = Comportamento que eu normalmente não faria, mas para esse sistema pequeno faz sentido

            modelBuilder.Entity<Nota>(entity =>
            {
                entity.ToTable(tb =>
                {
                    tb.HasCheckConstraint(
                        "CK_Nota_Valor",
                        "valor >= 1 AND valor <= 10"
                    );
                });
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
