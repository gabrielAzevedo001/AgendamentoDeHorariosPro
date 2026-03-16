using AgendamentoDeHorariosPro.Models;
using Microsoft.EntityFrameworkCore;

namespace AgendamentoDeHorariosPro.Data
{
    public class AppDbContext : DbContext
    {
        //Configurações do Banco de Dados
        public AppDbContext(DbContextOptions options) : base(options) { }

        //Criar os schemas do Banco de Dados
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Profissional> Profissionais { get; set; }
        public DbSet<Agenda> Agendas { get; set; }

        
    }
}
