using EstudoSAPUI5.Application.Dtos;
using EstudoSAPUI5.Application.Interfaces;
using EstudoSAPUI5.Application.Validator;
using EstudoSAPUI5.Domain.Entidades;
using EstudoSAPUI5.Domain.Repositorios;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudoSAPUI5.Application.Service;
public class UsuarioService : IUsuarioService
{
    private readonly IEstudoSAPUIRepositorio _estudoSAPUIRepositorio;
    private readonly IAuthService _authService;
    private readonly ValidarLogin _validations;
    public UsuarioService(IEstudoSAPUIRepositorio estudoSAPUIRepositorio, ValidarLogin validations, IAuthService authService)
    {
        _estudoSAPUIRepositorio = estudoSAPUIRepositorio;
        _validations = validations;
        _authService = authService;
    }
    public async Task CadastrarUsuario(CadastroDto login)
    {
        var resultado = await _validations.ValidateAsync(login);

        if (!resultado.IsValid)
        {
            throw new ValidationException(string.Join("; ", resultado.Errors.Select(e => e.ErrorMessage)),
            resultado.Errors);
        }


        var converter = new ModeloLogin
        {
            Email = login.Email,
            Password = login.Password,
            Username = login.Username,
        };

        var testar = await _estudoSAPUIRepositorio.ValidarUsuarioAsync(converter);

        if (testar)
        {
            throw new Exception("O email já foi cadastrado no banco");
        }
            
        await _estudoSAPUIRepositorio.AdicionarAsync(converter);
    }

    public async Task<ModeloLogin> ProcurarPorIdAsync(int id)
    {
       var teste = await _estudoSAPUIRepositorio.ProcurarPorIdAsync(id) 
            ?? throw new Exception($"O Id procurado: {id} não existe");

        return teste;
    }

    public async Task DeletarPorIdAsync(int id)
    {
        var teste = await _estudoSAPUIRepositorio.ProcurarPorIdAsync(id)
            ?? throw new Exception($"O Id procurado: {id} não existe");

        await _estudoSAPUIRepositorio.DeletarPorIdAsync(id);
    }

    public async Task DeletarTarefaPorIdAsync(int id)
    {
        await _estudoSAPUIRepositorio.DeletarTarefaPorIdAsync(id);
    }

    public async Task<string> ValidarLogin(LoginDto loginDto)
    {
        var converter = new ModeloLogin()
        {
            Email = loginDto.Email,
            Password = loginDto.Password,
        };

        var existe = await _estudoSAPUIRepositorio.ValidarUsuarioAsync(converter);

        if (!existe)
        {
            throw new Exception("O usuario não existe");
        }

        var verificar = await _estudoSAPUIRepositorio.ProcurarUsuario(converter);

        if (converter!.Password != verificar!.Password)
        {
            throw new Exception("As credenciais estão incorretas");
        }
        var token = _authService.GerarToken(verificar.Id, verificar.Email);

        return token;
    }

    public async Task<IEnumerable<TarefasModelo>> BuscarTarefasUsuario(int userId)
    {
        var tarefas = await _estudoSAPUIRepositorio.BuscarTarefasUsuario(userId);

        return tarefas;

    }

    public async Task CadastrarTarefas(TarefaDto tarefaDto, int userId)
    {
        var tarefas = new TarefasModelo()
        {
            UserId = userId,
            DescriçãoTarefa = tarefaDto.DescriçãoTarefa,
        };

        if(string.IsNullOrWhiteSpace(tarefas.DescriçãoTarefa)) throw new Exception("O campo descricao não pode ser vazio ou nulo");

        await _estudoSAPUIRepositorio.CadastrarTarefas(tarefas);
    }

    
}
