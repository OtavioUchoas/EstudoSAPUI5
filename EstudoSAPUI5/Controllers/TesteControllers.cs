using EstudoSAPUI5.Application.Dtos;
using EstudoSAPUI5.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace EstudoSAPUI5.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TesteControllers : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public TesteControllers(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost]
        [Route("/cadastrar")]

        public async Task<IActionResult> CadastrarUsuario(CadastroDto login)
        {
            try
            {
                await _usuarioService.CadastrarUsuario(login);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Mensagem = ex.Message });

            }

        }

        [HttpGet]
        [Authorize]
        [Route("todos/id")]
        public async Task<IActionResult> ProcurarPorIdAsync(int id)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("Usuário não autenticado");

                var usuario = await _usuarioService.ProcurarPorIdAsync(id);
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Authorize]
        [Route("delete/{id}")]

        public async Task<IActionResult> DeletarPorIdAsync(int id)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("Usuário não autenticado");

                await _usuarioService.DeletarPorIdAsync(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete]
        [Authorize]
        [Route("/delete/{id}")]
        public async Task<IActionResult> DeletarTarefaPorIdAsync(int id)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("Usuário não autenticado");

                await _usuarioService.DeletarTarefaPorIdAsync(id);
                return Ok();
            }
            catch(Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPost]
        [Route("/login")]
        public async Task<IActionResult> LoginAsync(LoginDto modelologin)
        {
            try
            {
                var token = await _usuarioService.ValidarLogin(modelologin);
                return Ok(new { Token = token });
            }
            catch (Exception ex)
            {
                return BadRequest(new {Mensagem =  ex.Message });
            }
        }
        
        [HttpGet]
        [Authorize]
        [Route("/tarefas")]
        public async Task<IActionResult> ObterTarefasUsuario()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("Usuário não autenticado");

                var tarefas = await _usuarioService.BuscarTarefasUsuario(int.Parse(userId));

                return Ok(tarefas); 
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem =  ex.Message });
            }
        }

        [HttpPost]
        [Authorize]
        [Route("/tarefas")]
        public async Task<IActionResult> CadastrarTarefas(TarefaDto tarefaDto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("Usuário não autenticado");

                await _usuarioService.CadastrarTarefas(tarefaDto, int.Parse(userId));

                return Ok();
            }            
            catch(Exception ex)
            {
                return BadRequest(new {Mensagem =  ex.Message });
            }
        }
        
    }
}
