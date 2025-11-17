using EstudoSAPUI5.Application.Dtos;
using EstudoSAPUI5.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudoSAPUI5.Application.Interfaces;
public interface IUsuarioService
{
    Task CadastrarUsuario(CadastroDto login);
    Task<ModeloLogin> ProcurarPorIdAsync(int id);

    Task DeletarPorIdAsync(int id);

    Task DeletarTarefaPorIdAsync(int id);

    Task<string> ValidarLogin(LoginDto modeloLogin);

    Task<IEnumerable<TarefasModelo>> BuscarTarefasUsuario(int userId);

    Task CadastrarTarefas(TarefaDto tarefaDto, int userId);




}
