using IOTAutenticacao.Models;
using Microsoft.EntityFrameworkCore;

namespace IOTAutenticacao.Data;

/// <summary>
/// Contexto do banco de dados da aplicação.
/// Responsável por gerenciar a conexão com o Oracle e o mapeamento das entidades via Entity Framework Core.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>Tabela que armazena os cartões cadastrados.</summary>
    public DbSet<Cartao> Cartoes => Set<Cartao>();

    /// <summary>Tabela que armazena a auditoria de acessos da catraca/porta.</summary>
    public DbSet<HistoricoAcesso> Historicos => Set<HistoricoAcesso>();

    /// <summary>
    /// Método executado no momento em que o EF Core vai criar o modelo do banco de dados.
    /// Usado para ensinar ao Entity Framework as regras específicas e o dialeto do Oracle.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cartao>()
            .Property(c => c.Ativo)
            .HasColumnType("NUMBER(1)");
    }
}
