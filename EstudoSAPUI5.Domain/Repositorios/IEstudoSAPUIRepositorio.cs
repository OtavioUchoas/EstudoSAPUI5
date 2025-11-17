using EstudoSAPUI5.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudoSAPUI5.Domain.Repositorios;
public interface IEstudoSAPUIRepositorio
{
    Task AdicionarAsync(ModeloLogin login);

    Task<bool> ValidarUsuarioAsync(ModeloLogin login);

    Task<ModeloLogin?> ProcurarPorIdAsync(int id);

    Task DeletarPorIdAsync(int id);

    Task DeletarTarefaPorIdAsync(int id);

    Task<ModeloLogin?> ProcurarUsuario(ModeloLogin modeloLogin);

    Task<IEnumerable<TarefasModelo>> BuscarTarefasUsuario(int userId);
    Task<TarefasModelo> CadastrarTarefas(TarefasModelo tarefasModelo);


}
