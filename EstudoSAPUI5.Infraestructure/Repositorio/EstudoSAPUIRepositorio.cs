using EstudoSAPUI5.Domain.Entidades;
using EstudoSAPUI5.Domain.Repositorios;
using EstudoSAPUI5.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudoSAPUI5.Infraestructure.Repositorio;
public class EstudoSAPUIRepositorio : IEstudoSAPUIRepositorio
{
    private readonly EstudoSAPUI5DbContext _context;
    public EstudoSAPUIRepositorio(EstudoSAPUI5DbContext context)
    {
        _context = context;
    }
    public async Task AdicionarAsync(ModeloLogin login)
    {
        _context.Usuarios.Add(login);

        await _context.SaveChangesAsync();
    }

    public async Task<bool> ValidarUsuarioAsync(ModeloLogin login)
    {
        return await _context.Usuarios.AnyAsync(x => x.Email == login.Email);
    }

    public async Task<ModeloLogin?> ProcurarPorIdAsync(int id)
    {
        var teste = await _context.Usuarios.FindAsync(id);

        return teste;
    }
    public async Task DeletarPorIdAsync(int id)
    {
        await _context.Usuarios.Where(u => u.Id == id).ExecuteDeleteAsync();
    }

    public async Task DeletarTarefaPorIdAsync(int id)
    {
        await _context.Tarefas.Where(u => u.Id == id).ExecuteDeleteAsync();
    }

    public async Task<ModeloLogin?> ProcurarUsuario(ModeloLogin modeloLogin)
    {
        return await _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(x => x.Email == modeloLogin.Email);
    }

    public async Task<IEnumerable<TarefasModelo>> BuscarTarefasUsuario(int userId)
    {
        var tarefas = await _context.Tarefas.Where(x => x.UserId == userId).ToListAsync();

        return tarefas;

    }

    public async Task<TarefasModelo> CadastrarTarefas(TarefasModelo tarefasModelo)
    {
        await _context.Tarefas.AddAsync(tarefasModelo);

        await _context.SaveChangesAsync();

        return tarefasModelo;
    }
}
