using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudoSAPUI5.Domain.Entidades;
public class TarefasModelo
{
    public int Id { get; set; }

    public int UserId {  get; set; }

    public string DescriçãoTarefa { get; set; } = string.Empty;


    public ModeloLogin Usuario { get; set; } = null!;
}
