using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudoSAPUI5.Domain.Entidades;
public class ModeloLogin
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;

    public ICollection<TarefasModelo> Tarefas { get; set; } = new List<TarefasModelo>();

}
