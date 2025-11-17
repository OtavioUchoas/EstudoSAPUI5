using EstudoSAPUI5.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudoSAPUI5.Infraestructure.Data;
public class EstudoSAPUI5DbContext : DbContext
{
    public EstudoSAPUI5DbContext(DbContextOptions<EstudoSAPUI5DbContext> options)
     : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TarefasModelo>()
            .HasOne(t => t.Usuario)
            .WithMany(u => u.Tarefas)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public DbSet<ModeloLogin> Usuarios { get; set; }

    public DbSet<TarefasModelo> Tarefas { get; set; }

}
