using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudoSAPUI5.Application.Interfaces;
public interface IAuthService
{
    string GerarToken(int userId, string email);
}
